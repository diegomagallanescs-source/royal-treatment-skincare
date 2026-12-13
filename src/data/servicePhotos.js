// Photos for the service pages, chosen by category. These are the same facial
// photos already used on the home page, so they're known to load and match the site.
const img = (id) => `https://images.unsplash.com/photo-${id}?w=1600&q=80&auto=format&fit=crop`

const MASK_BRUSH = { url: img('1570172619644-dfd03ed5d881'), alt: 'Esthetician brushing a facial mask onto a client' }
const WHITE_MASK = { url: img('1616394584738-fc6e612e71b9'), alt: 'Client relaxing with a facial mask' }
const SERUM = { url: img('1515377905703-c4788e51af15'), alt: 'Professional skincare serum being applied' }

const BY_CATEGORY = {
  Consultations: WHITE_MASK,
  Facials: MASK_BRUSH,
  'Light Therapy': WHITE_MASK,
  'Advanced Treatments': SERUM,
  'Chemical Peels': MASK_BRUSH,
  'Add-Ons': WHITE_MASK,
}

export function servicePhoto(service) {
  return BY_CATEGORY[service?.category] ?? MASK_BRUSH
}
