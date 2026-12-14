// One photo per service, taken from the same service's page on the original
// royaltreatmentskincare.net site. Files live in public/images/services/.
// Some services share a photo there too (e.g. both Vitamin C facials).
const PHOTO_BY_ID = {
  1: 'skin-consultation',
  2: 'acne-facial',
  3: 'acne-facial-with-blue-light-therapy',
  4: 'eye-peptides-collagen-treatment-add-on',
  5: 'back-acne-treatment',
  6: 'cleansing-facial',
  7: 'cleansing-facial-for-men',
  8: 'vitamin-c-facial',
  9: 'vitamin-c-facial',
  10: 'firm-skin-facial',
  11: 'firm-skin-facial',
  12: 'glo-and-rejuvenate-stamping-facial',
  13: 'berry-bliss-facial',
  14: 'pumpkin-peel-facial',
  15: 'oxygen-facial',
  16: 'radiofrequency-facial-with-red-light',
  17: 'microcurrent-facial',
  18: 'hydrofacial',
  19: 'hydrofacial-with-radiofrequency',
  20: 'glo-and-rejuvenate-stamping-facial',
  21: 'light-therapy-add-on-to-any-facial',
  22: 'light-therapy-add-on-to-any-facial',
  23: 'co2-carboxy-therapy',
  24: 'microdermabrasion-add-on-to-any-facial',
  25: 'microdermabrasion-add-on-to-any-facial',
  26: 'micro-needling',
  27: 'micro-needling-with-stem-cells',
  28: 'advanced-radiofrequency-microneedling',
  29: 'dermaplaning',
  30: 'dermaplaning',
  31: 'high-intensity-focused-ultrasound',
  32: 'jessner-peel',
  33: 'salicylic-peel',
  34: 'tca-peel',
  35: 'vi-peel',
  36: 'vi-peel-advanced',
  37: 'vi-peel-precision-plus',
  38: 'vi-peel-purify',
  39: 'vi-peel-precision-peptides',
  40: 'vi-peel-purify-with-precision-peptides',
  41: 'kenalog-10-or-40',
  42: 'micro-needling',
}

// Before-and-after and product shots: shown whole on cards, never cropped
const SHOW_WHOLE = new Set([16, 23, 27, 28, 35, 36, 37, 38, 39, 40, 41])

/** The service's photo, or null for a service added later that has none. */
export function servicePhoto(service) {
  const file = PHOTO_BY_ID[service?.id]
  return file
    ? {
        url: `/images/services/${file}.jpg`,
        alt: `${service.name} at Royal Treatment Skincare`,
        whole: SHOW_WHOLE.has(service.id),
      }
    : null
}
