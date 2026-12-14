import { useEffect } from 'react'
import useCatalog from '../hooks/useCatalog'
import BookLink from './BookLink'
import { STUDIO_PHONE, STUDIO_PHONE_TEL, serviceHref } from '../config'
import { servicePhoto } from '../data/servicePhotos'

function serviceIdFromUrl() {
  const match = window.location.hash.match(/^#\/services\/(\d+)/)
  return match ? Number(match[1]) : null
}

/**
 * Turns the stored description text into readable blocks:
 *   "• item" lines → bullet list, short "Heading:" lines → subheadings, the rest → paragraphs.
 */
function toBlocks(text) {
  const blocks = []
  for (const raw of (text ?? '').split('\n')) {
    const line = raw.trim()
    if (!line) continue
    if (line.startsWith('•')) {
      const item = line.replace(/^•\s*/, '')
      const last = blocks[blocks.length - 1]
      if (last?.type === 'list') last.items.push(item)
      else blocks.push({ type: 'list', items: [item] })
    } else if (line.endsWith(':') && line.length <= 40) {
      blocks.push({ type: 'heading', text: line.slice(0, -1) })
    } else {
      blocks.push({ type: 'p', text: line })
    }
  }
  return blocks
}

export default function ServiceDetailPage() {
  const { catalog, loading } = useCatalog()
  const id = serviceIdFromUrl()
  const service = catalog.services.find((s) => s.id === id)
  const addOns = catalog.services.filter((s) => s.isAddOn)

  useEffect(() => {
    if (service) document.title = `${service.name} · Royal Treatment Skincare`
  }, [service])

  if (!service) {
    return (
      <main className="container sd-missing">
        {loading ? (
          <p className="adm-muted">Loading…</p>
        ) : (
          <>
            <h1>We couldn’t find that treatment</h1>
            <p>
              <a href="#/services" className="btn-primary">
                See all services
              </a>
            </p>
          </>
        )}
      </main>
    )
  }

  const photo = servicePhoto(service)
  const blocks = toBlocks(service.description)

  return (
    <main className="sd-page">
      {/* ── Header: title beside the photo. The photo is never cropped, so
              before-and-after pictures show both halves. ── */}
      <section className="sd-hero">
        <div className={`container sd-hero-inner${photo ? '' : ' no-photo'}`}>
          <div>
            <a href="#/services" className="sd-back">
              ← All services
            </a>
            {service.isFeatured && <span className="svc-featured-badge">✦ Facial of the Month</span>}
            <span className="sd-category">{service.category}</span>
            <h1 className="sd-title">{service.name}</h1>
          </div>
          {photo && <img className="sd-photo" src={photo.url} alt={photo.alt} />}
        </div>
      </section>

      <div className="container sd-body">
        {/* ── Full description ── */}
        <article className="sd-desc">
          {blocks.length ? (
            blocks.map((b, i) =>
              b.type === 'list' ? (
                <ul key={i}>
                  {b.items.map((item) => (
                    <li key={item}>{item}</li>
                  ))}
                </ul>
              ) : b.type === 'heading' ? (
                <h3 key={i}>{b.text}</h3>
              ) : (
                <p key={i}>{b.text}</p>
              ),
            )
          ) : (
            <p>
              Ask Dawn about this treatment when you book, or call <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a> and
              we’ll walk you through what to expect.
            </p>
          )}

          {/* Suggest add-ons on treatment pages */}
          {!service.isAddOn && addOns.length > 0 && (
            <section className="sd-addons" aria-labelledby="addons-title">
              <h2 id="addons-title">Popular add-ons</h2>
              <div className="sd-addon-grid">
                {addOns.map((a) => (
                  <a key={a.id} href={serviceHref(a.id)} className="sd-addon">
                    <span className="sd-addon-name">{a.name.replace(/\s*\(Add-on.*\)\s*$/i, '')}</span>
                    <span className="sd-addon-meta">
                      +{a.durationLabel} · +{a.priceLabel}
                    </span>
                  </a>
                ))}
              </div>
            </section>
          )}
        </article>

        {/* ── Booking card ── */}
        <aside className="sd-card" aria-label="Book this treatment">
          <dl className="sd-facts">
            <div>
              <dt>Duration</dt>
              <dd>{service.durationLabel}</dd>
            </div>
            <div>
              <dt>Price</dt>
              <dd>{service.priceLabel}</dd>
            </div>
            <div>
              <dt>Category</dt>
              <dd>{service.category}</dd>
            </div>
          </dl>

          {service.isAddOn ? (
            <>
              <p className="sd-card-note">This is an add-on. Choose any facial, then add it in the next step.</p>
              <BookLink className="btn-primary">Book a facial</BookLink>
            </>
          ) : (
            <BookLink serviceId={service.id} className="btn-primary">
              Book this treatment
            </BookLink>
          )}

          <p className="sd-card-note">
            Questions? Call <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a>
          </p>
        </aside>
      </div>
    </main>
  )
}
