import { useEffect } from 'react'
import { selectionTotals } from './format'

/**
 * "Add anything to your facial?" — shown right after a treatment is chosen.
 * Bottom sheet on phones, centered dialog on desktop. Totals update live.
 */
export default function AddOnSheet({ catalog, service, addOnIds, onToggle, onContinue, onBack }) {
  const addOns = catalog.services.filter((s) => s.isAddOn)
  const totals = selectionTotals(catalog, service.id, addOnIds)

  useEffect(() => {
    document.body.style.overflow = 'hidden'
    const onKey = (e) => e.key === 'Escape' && onBack()
    window.addEventListener('keydown', onKey)
    return () => {
      document.body.style.overflow = ''
      window.removeEventListener('keydown', onKey)
    }
  }, [onBack])

  return (
    <div className="bk-sheet-backdrop" onMouseDown={(e) => e.target === e.currentTarget && onBack()}>
      <div className="bk-sheet" role="dialog" aria-modal="true" aria-labelledby="addons-title">
        <div className="bk-sheet-handle" aria-hidden="true" />
        <header className="bk-sheet-head">
          <p className="bk-eyebrow">Step 2 · Add-ons</p>
          <h2 id="addons-title">Add anything to your {service.name}?</h2>
          <p className="bk-muted">Optional extras done in the same visit. Each one adds time to your appointment.</p>
        </header>

        <div className="bk-addon-list">
          {addOns.map((a) => {
            const on = addOnIds.includes(a.id)
            return (
              <label key={a.id} className={`bk-addon${on ? ' on' : ''}`}>
                <input type="checkbox" checked={on} onChange={() => onToggle(a.id)} />
                <span className="bk-addon-check" aria-hidden="true">{on ? '✓' : ''}</span>
                <span className="bk-addon-text">
                  <span className="bk-addon-name">{a.name.replace(/\s*\(Add-on.*\)\s*$/i, '')}</span>
                  {a.description && <span className="bk-addon-desc">{a.description.split('\n')[0]}</span>}
                </span>
                <span className="bk-addon-meta">
                  <span>+{a.durationLabel}</span>
                  <span>+{a.priceLabel}</span>
                </span>
              </label>
            )
          })}
        </div>

        <footer className="bk-sheet-foot">
          <div className="bk-sheet-total">
            <span className="bk-muted">Total</span>
            <strong>
              {totals.durationLabel} · {totals.priceLabel}
            </strong>
          </div>
          <button type="button" className="bk-btn bk-btn-primary bk-btn-lg" onClick={onContinue}>
            {addOnIds.length ? `Continue with ${addOnIds.length} add-on${addOnIds.length > 1 ? 's' : ''}` : 'No thanks, continue'}
          </button>
        </footer>
      </div>
    </div>
  )
}
