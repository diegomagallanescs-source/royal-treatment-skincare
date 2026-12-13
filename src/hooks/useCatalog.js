import { useEffect, useState } from 'react'
import { getCatalog } from '../api/booking'
import { FALLBACK_CATALOG } from '../data/servicesData'

// One fetch per page load, shared by every component that needs services
let cached = null
let inflight = null

function loadCatalog() {
  if (cached) return Promise.resolve(cached)
  inflight ??= getCatalog()
    .then((data) => {
      cached = { catalog: data, live: true }
      return cached
    })
    .catch(() => {
      inflight = null // allow a retry on the next page that asks
      return { catalog: FALLBACK_CATALOG, live: false }
    })
  return inflight
}

/**
 * The services list. Renders the fallback instantly, then swaps in live data.
 * `live` is false when the API couldn't be reached (booking won't work then).
 */
export default function useCatalog() {
  const [state, setState] = useState(() => cached ?? { catalog: FALLBACK_CATALOG, live: false, loading: true })

  useEffect(() => {
    let active = true
    loadCatalog().then((result) => active && setState({ ...result, loading: false }))
    return () => {
      active = false
    }
  }, [])

  return state
}
