// Offline fallback for the services list.
//
// The live list comes from the API (GET /api/v1/services), which reads the
// database. This file is only used if the API can't be reached, so the
// Services page never goes blank. It reads the same JSON the database was
// seeded from, so both start identical. Edit services in /rt-admin (later)
// or the database — not here.
import seed from '../../api/RoyalTreatment.Infrastructure/Seed/services.json'
import { formatDuration } from '../utils/dateUtils'

const CATEGORY_ORDER = ['Consultations', 'Facials', 'Light Therapy', 'Advanced Treatments', 'Chemical Peels', 'Add-Ons']

export function priceLabel(cents, from) {
  if (cents === 0 && !from) return 'FREE'
  const amount = (cents / 100).toLocaleString('en-US', {
    minimumFractionDigits: cents % 100 ? 2 : 0,
    maximumFractionDigits: 2,
  })
  return from ? `Starting at $${amount}` : `$${amount}`
}

/** Same shape as the API's CatalogResponse. */
export const FALLBACK_CATALOG = {
  categories: CATEGORY_ORDER.filter((c) => seed.some((s) => s.category === c)),
  services: seed.map((s) => ({
    id: s.id,
    name: s.name,
    category: s.category,
    description: s.description,
    durationMinutes: s.durationMinutes,
    durationLabel: formatDuration(s.durationMinutes),
    priceCents: s.priceCents,
    priceFrom: s.priceFrom,
    priceLabel: priceLabel(s.priceCents, s.priceFrom),
    isAddOn: s.isAddOn,
    isFeatured: s.isFeatured,
  })),
}
