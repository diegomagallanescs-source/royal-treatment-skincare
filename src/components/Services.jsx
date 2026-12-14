import { useEffect, useRef } from 'react'
import { CONSULTATION_ID, bookLinkProps, serviceHref } from '../config'
import useCatalog from '../hooks/useCatalog'

// The treatments highlighted on the home page. `id` is the real service: name,
// price and duration come from the service list, so they never drift.
const HIGHLIGHTS = [
  { id: 1, description: 'A personalized skin analysis to understand your unique concerns and create a custom treatment plan.' },
  { id: 2, description: 'A targeted deep-cleansing treatment designed to calm inflammation, clear congestion, and balance acne-prone skin.' },
  { id: 6, description: 'A thorough purifying cleanse that removes impurities and leaves your complexion refreshed and revitalized.' },
  { id: 8, description: 'A brightening treatment packed with antioxidants to even skin tone, reduce dark spots, and restore luminosity.' },
  { id: 24, description: 'A professional exfoliation treatment that resurfaces the skin, minimizes pores, and reveals a smoother texture.' },
  { id: 15, description: 'Infuses the skin with pure oxygen and nourishing serums for an instant, luminous glow.' },
  { id: 17, description: 'A non-invasive lifting treatment that uses low-level electrical currents to tone, firm, and sculpt facial contours.' },
  { id: 26, description: 'Stimulates natural collagen production to reduce fine lines, acne scars, and uneven texture for visibly younger skin.' },
  { id: 27, description: 'Advanced collagen induction therapy combined with regenerative stem cell growth factors for accelerated skin renewal.' },
  { id: 36, description: 'A medical-grade chemical peel that corrects signs of aging, hyperpigmentation, and sun damage at a cellular level.' },
  { id: 31, description: 'High Intensity Focused Ultrasound delivers non-surgical skin tightening and lifting with zero downtime.' },
]

export default function Services() {
  const ref = useRef(null)
  const { catalog } = useCatalog()
  const cards = HIGHLIGHTS.map((h) => ({ ...h, service: catalog.services.find((s) => s.id === h.id) })).filter((h) => h.service)

  useEffect(() => {
    const observer = new IntersectionObserver(
      (entries) => entries.forEach((e) => e.isIntersecting && e.target.classList.add('visible')),
      { threshold: 0.08 }
    )
    ref.current?.querySelectorAll('.fade-in').forEach((el) => observer.observe(el))
    return () => observer.disconnect()
  }, [])

  return (
    <section className="services" id="services" ref={ref}>
      <div className="container">
        <div className="services-header fade-in">
          <span className="section-label">Our Menu</span>
          <h2 className="section-title">Treatments & Services</h2>
          <p className="section-subtitle">
            Every service includes our signature hand moisturizing treatment — because your hands deserve the royal treatment too.
          </p>
        </div>

        <div className="services-grid">
          {cards.map(({ id, service: s, description }, i) => (
            <div key={id} className="service-card fade-in" style={{ transitionDelay: `${(i % 3) * 0.08}s` }}>
              <div className="service-card-top">
                <h3 className="service-name">
                  <a href={serviceHref(id)}>{s.name}</a>
                </h3>
                <span className="service-price">{s.priceCents === 0 && !s.priceFrom ? 'Free' : s.priceLabel.replace('Starting at', 'From')}</span>
              </div>
              <span className="service-duration">{s.durationLabel}</span>
              <p className="service-desc">{description}</p>
              <a href={serviceHref(id)} className="service-book-link" aria-label={`Read more about ${s.name}`}>
                Read more →
              </a>
            </div>
          ))}
        </div>

        <div className="services-cta fade-in">
          <p style={{ color: 'var(--gray)', fontSize: '0.9rem', marginBottom: '1.25rem' }}>
            Not sure which treatment is right for you?
          </p>
          <a {...bookLinkProps(CONSULTATION_ID)} className="btn-primary">
            Book a Free Consultation
          </a>
        </div>
      </div>
    </section>
  )
}
