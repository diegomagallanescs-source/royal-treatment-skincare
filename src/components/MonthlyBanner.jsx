import { monthlyContent } from '../monthlyContent'

export default function MonthlyBanner() {
  const { banner } = monthlyContent

  return (
    <div className="monthly-banner">
      <p>
        {banner.message}&nbsp;&nbsp;
        {banner.ctaLink.startsWith('#') ? (
          <a href={banner.ctaLink}>{banner.ctaText} →</a>
        ) : (
          <a href={banner.ctaLink} target="_blank" rel="noopener noreferrer">
            {banner.ctaText} →
          </a>
        )}
      </p>
    </div>
  )
}
