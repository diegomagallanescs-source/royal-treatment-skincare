import { useState } from 'react'
import useCatalog from '../hooks/useCatalog'
import BookLink from './BookLink'
import { blurb } from '../booking/format'
import { servicePhoto } from '../data/servicePhotos'
import { STUDIO_PHONE, STUDIO_PHONE_TEL, serviceHref } from '../config'

export default function ServicesPage() {
  const [activeCategory, setActiveCategory] = useState('All')
  const { catalog } = useCatalog()
  const { services, categories } = catalog

  // The featured treatment ("Facial of the Month") leads the All list,
  // and only appears there — not repeated in its own category tab
  const featured = services.find((s) => s.isFeatured)
  const filtered =
    activeCategory === 'All'
      ? featured
        ? [featured, ...services.filter((s) => s.id !== featured.id)]
        : services
      : services.filter((s) => s.category === activeCategory && !s.isFeatured)

  return (
    <div className="svc-page">

      {/* ── Page header ── */}
      <div className="svc-page-header">
        <div className="container">
          <span className="section-label">Treatments</span>
          <h1 className="svc-page-title">Our Services</h1>
          <p className="svc-page-subtitle">
            Licensed esthetic treatments by Dawn — 30+ years of experience,
            tailored to your skin.{' '}
            <BookLink>Book online</BookLink> or call{' '}
            <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a> to schedule.
          </p>
        </div>
      </div>

      {/* ── Category tabs ── */}
      <div className="svc-tabs-wrap">
        <div className="svc-tabs container">
          {['All', ...categories].map((cat) => (
            <button
              key={cat}
              className={`svc-tab${activeCategory === cat ? ' active' : ''}`}
              onClick={() => setActiveCategory(cat)}
            >
              {cat}
            </button>
          ))}
        </div>
      </div>

      {/* ── Count ── */}
      <div className="container svc-count-row">
        <span className="svc-count">
          {filtered.length} service{filtered.length !== 1 ? 's' : ''}
          {activeCategory !== 'All' ? ` · ${activeCategory}` : ''}
        </span>
      </div>

      {/* ── Grid ── */}
      <div className="container svc-grid-wrap">
        <div className="svc-grid">
          {filtered.map((svc) => (
            <ServiceCard key={svc.id} svc={svc} />
          ))}
        </div>
      </div>

      {/* ── Bottom CTA ── */}
      <div className="svc-bottom-cta">
        <div className="container">
          <div className="svc-cta-inner">
            <div>
              <h3>Ready to book?</h3>
              <p>
                Not sure which treatment is right for you? Start with a free
                consultation and we'll build a plan around your skin goals.
              </p>
            </div>
            <div className="svc-cta-buttons">
              <BookLink className="btn-primary">Book Appointment</BookLink>
              <a href={STUDIO_PHONE_TEL} className="btn-outline">
                Call {STUDIO_PHONE}
              </a>
            </div>
          </div>
        </div>
      </div>

    </div>
  )
}

function ServiceCard({ svc }) {
  const photo = servicePhoto(svc)
  return (
    <article
      className={`svc-card${svc.isAddOn ? ' svc-card--addon' : ''}${svc.isFeatured ? ' svc-card--featured' : ''}`}
    >
      {/* Photo links to the service's own page, like "Read more" */}
      {photo && (
        <a href={serviceHref(svc.id)} className={`svc-photo${photo.whole ? ' whole' : ''}`} tabIndex={-1} aria-hidden="true">
          <img src={photo.url} alt="" loading="lazy" style={{ objectPosition: photo.focus }} />
        </a>
      )}

      {svc.isFeatured && <span className="svc-featured-badge">✦ Facial of the Month</span>}

      {/* Card top: name + duration */}
      <div className="svc-card-top">
        <h3 className="svc-name">{svc.name}</h3>
        <span className="svc-duration">{svc.durationLabel}</span>
      </div>

      {blurb(svc.description) && <p className="svc-sub">{blurb(svc.description)}</p>}

      {svc.isAddOn && <p className="svc-addon-note">Add to any facial when you book</p>}

      {/* Footer: price + read more + book */}
      <div className="svc-card-footer">
        <span className={`svc-price${svc.priceCents === 0 && !svc.priceFrom ? ' svc-price--free' : ''}`}>
          {svc.priceLabel}
        </span>
        <div className="svc-card-actions">
          <a href={serviceHref(svc.id)} className="svc-readmore" aria-label={`Read more about ${svc.name}`}>
            Read more
          </a>
          {!svc.isAddOn && (
            <BookLink serviceId={svc.id} className="svc-book-btn" aria-label={`Book ${svc.name}`}>
              Book Now
            </BookLink>
          )}
        </div>
      </div>

    </article>
  )
}
