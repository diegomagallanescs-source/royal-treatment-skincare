import { monthlyContent } from '../monthlyContent'

export default function MonthlyBanner() {
  const { banner } = monthlyContent

  return (
    <div className="monthly-banner">
      <p>{banner.message}</p>
    </div>
  )
}
