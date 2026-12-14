using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoyalTreatment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnrichServiceDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "A free 30-minute visit to get to know your skin and plan the right treatments for it.\nEvery individual's skin is unique, and this is where we find the path to healthy, radiant skin for yours. Dawn takes the time to listen to your concerns and goals, looks closely at your skin's current condition, and designs a routine and treatment plan around you.\nBenefits:\n• A clear picture of your skin type and concerns\n• Honest advice on which treatments will help, and which you don't need\n• A home-care routine that fits your life and budget\n• A chance to ask questions before committing to anything\nWhat to expect:\nA relaxed conversation and skin analysis. Bring the products you currently use, or a photo of them.\nGood to know:\n• Great for first-time clients\n• Perfect if you're not sure which facial to choose");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "A deep-exfoliating facial that helps clear breakouts for teens and adults.\nWe cleanse thoroughly, exfoliate, and clear congested pores, then calm the skin so it can heal.\nBenefits:\n• Unclogs pores and removes excess oil\n• Helps reduce active breakouts and blackheads\n• Calms redness and irritation\n• Leaves skin clearer, smoother and more balanced\nWhat to expect:\nCleansing, exfoliation, gentle extractions where needed, a treatment mask and hydration.\nGood to know:\n• Pause retinoids and strong acids a few days before\n• A series of visits gives the best results for ongoing acne");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Our acne facial with Blue Light Therapy to target breakout-causing bacteria.\nThis combines the deep exfoliation of our Acne Facial with Blue Light, a favorite for stubborn or recurring breakouts.\nBenefits:\n• Targets acne-causing bacteria\n• Helps calm redness and inflammation\n• Helps breakouts clear faster\n• Helps soften the appearance of acne marks\n• Unclogs pores and refreshes congested skin\nWhat to expect:\nA full acne facial followed by a relaxing Blue Light session, with your eyes protected.\nGood to know:\n• No downtime\n• Tell Dawn if you take medication that makes you sensitive to light\n• Results build best with a series of treatments");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "A brightening eye treatment with peptides and collagen, added to any facial.\nThe skin around the eyes is delicate and often the first place to show tiredness, stress and age. This add-on focuses on that area.\nBenefits:\n• Softens the look of fine lines and wrinkles\n• Helps reduce puffiness and the appearance of dark circles\n• Hydrates and nourishes delicate under-eye skin\n• Leaves eyes looking rested and refreshed\nWhat to expect:\nApplied gently around the eyes during your facial.\nGood to know:\n• An easy upgrade before an event or photos\n• Booked together with a facial");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "A deep-cleansing, exfoliating treatment that clears breakouts and congestion on the back.\nThe back is hard to reach and easy to clog. We give it the same care your face gets.\nBenefits:\n• Removes buildup, oil and dead skin\n• Helps clear and prevent back breakouts\n• Smooths rough texture\n• Great before vacations, weddings and open-back outfits\nWhat to expect:\nCleansing, exfoliation, extractions where needed and a soothing treatment mask.\nGood to know:\n• Wear a loose, clean top afterwards\n• Regular visits help keep breakouts from returning");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "A classic deep pore-cleansing facial that suits every skin type.\nThe perfect everyday reset when your skin feels dull, congested or just needs some care.\nBenefits:\n• Removes impurities, oil and makeup buildup\n• Unclogs pores\n• Gently exfoliates for a fresher surface\n• Hydrates and relaxes\nWhat to expect:\nCleanse, steam, exfoliation, extractions as needed, a mask chosen for your skin and moisturizer.\nGood to know:\n• A great first facial\n• Monthly visits help keep skin clear");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "A deep-cleansing facial tailored to men's skin, including bearded skin.\nMen's skin tends to be oilier, with larger pores and irritation from shaving. This treatment is built around that, and can be adjusted to work around a beard.\nBenefits:\n• Clears clogged pores and excess oil\n• Helps with razor irritation and ingrown hairs\n• Exfoliates dry, flaky skin under and around facial hair\n• Leaves skin refreshed and comfortable\nWhat to expect:\nCleanse, steam, exfoliation, extractions as needed, a calming mask and hydration.\nGood to know:\n• If you shave, do it the day before rather than the same morning");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 8,
                column: "Description",
                value: "A brightening Vitamin C facial for softer, more even, radiant skin.\nVitamin C is a powerful antioxidant that helps revitalize skin from the inside out and correct signs of sun and environmental damage.\nBenefits:\n• Helps fade brown spots and uneven tone\n• Smooths rough texture\n• Supports collagen production and elasticity\n• Protects against environmental stress\n• Leaves skin lighter, brighter and softer\nWhat to expect:\nCleansing, exfoliation, a Vitamin C treatment and mask, then hydration.\nGood to know:\n• Wear SPF daily to keep your glow");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 9,
                column: "Description",
                value: "Our Vitamin C facial with Yellow Light to brighten and even out skin tone.\nIt combines the antioxidant benefits of our Vitamin C Facial with Yellow Light Therapy.\nBenefits:\n• Brightens dull skin and helps fade discoloration\n• Supports collagen and elasticity\n• Helps even out pigmentation\n• Softens the look of sun damage and age spots\n• Helps calm redness, including rosacea-prone skin\nWhat to expect:\nA full Vitamin C facial followed by a gentle Yellow Light session, with your eyes protected.\nGood to know:\n• No downtime\n• Tell Dawn if you take medication that makes you sensitive to light\n• Wear SPF daily");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 10,
                column: "Description",
                value: "A firming facial with plant stem cell technology for lifted, lustrous skin.\nThis advanced treatment smooths, softens and revitalizes the complexion while toning to help restore elasticity and plumpness.\nBenefits:\n• Instantly smoother, more toned-looking skin\n• Softens the look of fine lines\n• Helps restore a plump, elastic feel\n• Deep hydration and glow\nWhat to expect:\nCleansing, exfoliation, a firming stem cell treatment and mask, then moisturizer.\nGood to know:\n• A lovely choice before a special occasion\n• Regular visits help maintain the effect");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 11,
                column: "Description",
                value: "Our firming facial with Red Light Therapy for extra lift and glow.\nWe pair the plant stem cell firming facial with Red Light Therapy, which supports the skin's own collagen.\nBenefits:\n• Lifted, smoother-looking skin\n• Helps restore elasticity and plumpness\n• Supports circulation\n• Helps calm inflammation\n• Supports collagen production\n• Softens the look of fine lines and wrinkles\nWhat to expect:\nA full firming facial followed by a relaxing Red Light session, with your eyes protected.\nGood to know:\n• No downtime\n• A series of treatments gives the best results");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 12,
                column: "Description",
                value: "A sweet, antioxidant-rich facial that hydrates and revitalizes your skin. ✨\nStrawberry and chocolate extracts feed the skin with antioxidants and moisture while you enjoy a delicious-smelling escape.\nBenefits:\n• Deep hydration\n• Helps soothe inflammation and fight bacteria\n• Protects against environmental stressors\n• Smoother, more radiant complexion\nWhat to expect:\nCleanse, gentle exfoliation, a strawberry and chocolate treatment mask and hydration.\nGood to know:\n• Tell Dawn about any food or fruit allergies\n• A favorite for gifts and celebrations");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 13,
                column: "Description",
                value: "An antioxidant berry facial that smooths, hydrates and brightens.\nA cocktail of berries delivers nutrients that leave skin silky and rehydrated. Berry good!\nBenefits:\n• Improves the look of fine lines\n• Helps even out pigmentation discoloration\n• Rehydrates dry, tired skin\n• Antioxidant protection and glow\nWhat to expect:\nCleanse, exfoliation, a berry treatment mask and moisturizer.\nGood to know:\n• Tell Dawn about any berry or fruit allergies");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 14,
                column: "Description",
                value: "A seasonal pumpkin enzyme peel that gently exfoliates and brightens.\nPumpkin is naturally rich in enzymes and antioxidants. It loosens dead skin for a fresh, smooth glow without the intensity of a strong chemical peel.\nBenefits:\n• Gently exfoliates dull, rough skin\n• Brightens and smooths the complexion\n• Antioxidant support, including vitamins A and C\n• Helps keep pores clear\nWhat to expect:\nCleansing, the pumpkin peel, a calming mask and hydration. A light tingle is normal.\nGood to know:\n• Tell Dawn about any pumpkin or squash allergy\n• Pause retinoids a few days before, and wear SPF afterwards");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 15,
                column: "Description",
                value: "A pure oxygen facial that infuses vitamins for instantly fresh, luminous skin.\nHollywood's best-kept secret: a hyperbaric anion oxygen system for all skin types. O2toDerm's special dome delivers anion oxygen, as found in the air of a deep forest, in an even flow to refresh the skin and help push vitamins and minerals in.\nBenefits:\n• Instant hydration and healthy glow\n• Refreshes tired, dehydrated or stressed skin\n• Helps calm irritation\n• Pairs well with other facials\nWhat to expect:\nCleansing, exfoliation and hydration, an antioxidant oxygen bomb whipping mask, an oxygen revitalizing ampoule under the dome, and oxygen moisture energy cream to finish.\nGood to know:\n• No downtime, so it's ideal before an event");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 16,
                column: "Description",
                value: "Radiofrequency warmth plus Red Light to firm and tone aging skin.\nRadiofrequency gently heats the skin to stimulate collagen, which naturally declines from around age 25. Red Light adds to the firming effect.\nBenefits:\n• Helps tighten sagging skin\n• Softens the look of wrinkles\n• Improves tone and texture\n• Supports new collagen\nWhat to expect:\nA comfortably warm handpiece is moved over the face, followed by Red Light.\nGood to know:\n• Recommended for ages 25 and up\n• Best as a series of at least six, two to three weeks apart, then monthly\n• Not for use with pacemakers, metal implants in the area or during pregnancy");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 17,
                column: "Description",
                value: "A MYOLIFT 600 microcurrent facial, like a gym workout for your face.\nLow-level electrical current gently stimulates facial muscles, collagen and elastin for a lifted, rejuvenated look.\nBenefits:\n• Lifts and tones facial contours\n• Tighter, clearer, more hydrated skin\n• A more youthful, awake appearance\n• Comfortable with no downtime\nWhat to expect:\nYou'll feel little more than a light tingle while the probes glide over your face.\nGood to know:\n• Once every four to eight weeks, depending on age and skin\n• Not for use with pacemakers, epilepsy or during pregnancy");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 18,
                column: "Description",
                value: "A deep-cleansing, hydrating Hydrofacial that leaves skin clear and glowing.\nThis treatment is in a class of its own: it cleanses, exfoliates, extracts and infuses in one session.\nBenefits:\n• Cleans and extracts blackheads, milia and congestion\n• Mechanical and chemical exfoliation\n• Infuses hydrating serums\n• Encourages non-invasive collagen production\nWhat to expect:\nA gentle vortex tip cleanses and suctions pores while serums are delivered to the skin.\nGood to know:\n• No downtime\n• Great monthly maintenance or before an event");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 19,
                column: "Description",
                value: "A Hydrofacial plus radiofrequency to clear, hydrate and firm.\nAll the deep cleansing and hydration of our Hydrofacial, with radiofrequency warmth and red light to support collagen.\nBenefits:\n• Extracts blackheads, milia and congestion\n• Exfoliates and infuses serums\n• Helps tighten sagging skin and soften wrinkles\n• Stimulates collagen for firmness\nWhat to expect:\nA Hydrofacial followed by a warming radiofrequency treatment.\nGood to know:\n• Great for skin 25 and older\n• Not for use with pacemakers, metal implants in the area or during pregnancy");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 20,
                column: "Description",
                value: "A Korean-inspired stem cell stamping facial for brighter, smoother skin.\nA quick, comfortable treatment that pairs stem cell solution with Red Light Therapy.\nBenefits:\n• Improves uneven tone, dullness and early signs of aging\n• Smooths texture and softens the look of pores and fine lines\n• Stimulates collagen for firmer, more elastic skin over time\n• Painless, just twice a month\nIncludes:\n• Steam facial cleansing\n• Stamping with Korean stem cell solution\n• Stem cell mask\n• Red Light Therapy\nGood to know:\n• A series of three is required, spaced two weeks apart\n• $150 each, or a special of $375 for all three");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 21,
                column: "Description",
                value: "A relaxing LED session with red, blue, yellow or infrared light.\nEach color works on a different concern. Please have one in mind when booking, or ask Dawn to help you choose.\nRed light:\n• Supports circulation\n• Helps calm inflammation\n• Supports collagen production\n• Softens the look of fine lines and wrinkles\nBlue light:\n• Targets acne-causing bacteria\n• Helps calm redness and inflammation\n• Helps breakouts clear faster\n• Helps soften the appearance of acne marks\nYellow light:\n• Helps even out pigmentation\n• Softens the look of sun damage and age spots\n• Helps calm redness, including rosacea-prone skin\nInfrared light:\n• Supports collagen production\n• Softens the look of lines and wrinkles\n• Helps skin tone look more even\nGood to know:\n• Painless, with no downtime\n• Tell Dawn if you take medication that makes you sensitive to light or have a history of seizures");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 22,
                column: "Description",
                value: "Add an LED light session to any facial to boost your results.\nChoose red, blue, yellow or infrared to match your skin concern. Please have one in mind when booking.\nRed light:\n• Supports circulation\n• Helps calm inflammation\n• Supports collagen production\n• Softens the look of fine lines and wrinkles\nBlue light:\n• Targets acne-causing bacteria\n• Helps calm redness and inflammation\n• Helps breakouts clear faster\n• Helps soften the appearance of acne marks\nYellow light:\n• Helps even out pigmentation\n• Softens the look of sun damage and age spots\n• Helps calm redness, including rosacea-prone skin\nInfrared light:\n• Supports collagen production\n• Softens the look of lines and wrinkles\n• Helps skin tone look more even\nGood to know:\n• Booked together with a facial\n• Painless, with no downtime");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 23,
                column: "Description",
                value: "A CO₂ carboxy treatment that firms, brightens and refreshes face and neck.\nThis innovative, non-invasive formula stimulates circulation and enhances oxygen delivery, supporting nutrient absorption and the skin's natural renewal.\nBenefits:\n• Firms and tightens, improving elasticity and fine lines\n• Helps clear congestion and acne-prone skin\n• Brightens for a more radiant complexion\n• Boosts circulation and supports lymphatic drainage\n• Refines the look of enlarged pores\nWhat to expect:\nThe treatment is applied to face and neck, where you may feel a light warmth and tingle.\nGood to know:\n• Suitable for most skin types\n• Little to no downtime");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 24,
                column: "Description",
                value: "Diamond-tip exfoliation that polishes away dull skin for a smoother, brighter complexion.\nDiamond heads gently buff the outer layer of skin, removing uneven cells while encouraging new collagen.\nBenefits:\n• Smooths rough, uneven texture\n• Softens the look of fine lines and wrinkles\n• Helps with dullness, clogged pores and light discoloration\n• Encourages collagen and elastin production\n• Lets skincare absorb better\nWhat to expect:\nCleansing, microdermabrasion passes, then a soothing serum and moisturizer.\nGood to know:\n• Skin may look a little pink for a short while\n• Wait a few days before using retinoids or acids, and wear SPF daily");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 25,
                column: "Description",
                value: "Add diamond-tip exfoliation to any facial for extra smoothness and glow.\nDiamond heads gently buff away dead, uneven skin before the rest of your facial.\nBenefits:\n• Smooths rough, uneven texture\n• Softens the look of fine lines and wrinkles\n• Helps with dullness, clogged pores and light discoloration\n• Encourages collagen and elastin production\n• Lets skincare absorb better\nGood to know:\n• Skin may look a little pink for a short while\n• Wait a few days before using retinoids or acids, and wear SPF daily\n• Booked together with a facial");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 26,
                column: "Description",
                value: "Micro-needling that tightens, lifts and smooths by boosting your own collagen.\nVery fine needles create tiny channels that prompt the skin to repair itself.\nBenefits:\n• Softens fine lines and wrinkles\n• Improves the look of acne scars\n• Helps with stretch marks and large pores\n• Tighter, more even texture over time\nWhat to expect:\nNumbing is used if needed, then the device is passed over the treatment area, followed by a calming serum.\nGood to know:\n• Expect redness, similar to a sunburn, for a day or two\n• Tell Dawn about active breakouts, blood thinners, keloid scarring or pregnancy before booking\n• Avoid sun, sweating and harsh products for a few days, and wear SPF\n• A series spaced about four weeks apart works best");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 27,
                column: "Description",
                value: "Intensive micro-needling with exosomes and plant stem cells for face and neck.\nThe V-Tech System is an advanced cosmeceutical system that pairs micro-needling with exosomes and vegetable stem cells, plus tissue regeneration technology.\nBenefits:\n• Stimulates collagen and elastin for a liquid bio-lifting effect\n• Tightens, lifts and rejuvenates\n• Reduces the look of fine lines, wrinkles and stretch marks\n• Supports healing and repair of aged or scarred skin\nWhat to expect:\nMicro-needling with the stem cell and exosome serums, then a calming finish.\nGood to know:\n• For best results, 3 treatments spaced 4 weeks apart\n• Price reflects face and neck\n• Expect redness, similar to a sunburn, for a day or two\n• Tell Dawn about active breakouts, blood thinners, keloid scarring or pregnancy before booking\n• Avoid sun, sweating and harsh products for a few days, and wear SPF");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 28,
                column: "Description",
                value: "Radiofrequency micro-needling that firms and renews at a deeper level.\nUltrafine needles deliver radiofrequency energy beneath the surface, triggering new collagen and elastin. It can be performed on all skin types, anywhere on the body, any time of year.\nBenefits:\n• Tighter, firmer, younger-acting skin\n• Smooths blemishes and uneven texture\n• Deeper serum penetration\n• Faster healing than traditional micro-needling\nPricing:\n• Under eyes: $195\n• Neck: $275\n• Face and neck: $475\nGood to know:\n• Best results from 3 treatments spaced 4–6 weeks apart\n• Not for use with pacemakers, metal implants in the area or during pregnancy\n• Expect redness, similar to a sunburn, for a day or two\n• Tell Dawn about active breakouts, blood thinners, keloid scarring or pregnancy before booking\n• Avoid sun, sweating and harsh products for a few days, and wear SPF");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 29,
                column: "Description",
                value: "A gentle blade exfoliation that leaves skin smooth, bright and free of peach fuzz.\nDermaplaning is a controlled exfoliation performed with a sterile surgical blade by a licensed professional. It lifts away the dull, uneven surface layer of skin. It isn't painful — most people compare the feel to a soft scraping — and there's no downtime. Hair does not grow back thicker or darker.\nBenefits:\n• Removes dead skin cells and fine vellus hair (peach fuzz) that can trap dirt, oil and debris\n• Softens rough texture for a smoother, brighter surface\n• Helps serums and skincare absorb more evenly\n• Makes makeup apply more smoothly\n• Helps keep pores looking clearer\nGood to know:\n• Not recommended over active breakouts, eczema or irritated skin\n• Wear SPF afterwards, since fresh skin is more sensitive to the sun\n• Can be combined with chemical peels for deeper exfoliation");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 30,
                column: "Description",
                value: "Add dermaplaning to any facial for silky-smooth, glowing skin.\nDermaplaning is a controlled exfoliation performed with a sterile surgical blade by a licensed professional. It lifts away the dull, uneven surface layer of skin. It isn't painful — most people compare the feel to a soft scraping — and there's no downtime. Hair does not grow back thicker or darker.\nBenefits:\n• Removes dead skin cells and fine vellus hair (peach fuzz) that can trap dirt, oil and debris\n• Softens rough texture for a smoother, brighter surface\n• Helps serums and skincare absorb more evenly\n• Makes makeup apply more smoothly\n• Helps keep pores looking clearer\nGood to know:\n• Not recommended over active breakouts, eczema or irritated skin\n• Wear SPF afterwards, since fresh skin is more sensitive to the sun\n• Booked together with a facial");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 31,
                column: "Description",
                value: "HIFU ultrasound that lifts and tightens without surgery.\nFocused ultrasound reaches deep below the surface to start your body's natural repair process, building new, strong collagen over time.\nBenefits:\n• Lifting, toning and tightening\n• No needles or incisions\n• Results continue to build for up to 6 months\n• Can last 18 months to 2 years\nPricing:\n• Eyes and forehead: $250\n• Neck: $300\n• Upper arm: $400\n• Touch-up: $475\n• Abdomen: $550\n• Full face: $600\n• Full face and neck: $750\nGood to know:\n• Responses vary, and sometimes collagen rebuilds without a visible change\n• Some clients benefit from more than one session; touch-ups can be done every 18 months\n• Tell Dawn about fillers, implants, pregnancy or skin conditions before booking");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 32,
                column: "Description",
                value: "A modified Jessner peel that targets discoloration, acne and lines.\nA blend of effective acids works together to renew the skin.\nBenefits:\n• Helps with melasma, freckles and sun damage\n• Improves acne and acne scars\n• Softens lines and wrinkles\n• Fresher, more even complexion\nWhat to expect:\nExpect some tightness, flaking or peeling for several days. Don't pick or scrub the skin, and wear SPF every day.\nGood to know:\n• Stop retinoids and exfoliating acids a few days beforehand\n• Tell Dawn if you're pregnant or nursing, on acne medication, prone to cold sores, or recently sunburned");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 33,
                column: "Description",
                value: "A salicylic peel that clears pores for oily and acne-prone skin.\nSalicylic acid works inside the pore, with antiseptic properties to help settle breakouts.\nBenefits:\n• Deeply cleanses pores and reduces oil\n• Helps treat acne and acne scars\n• Smooths and balances the complexion\n• Improves sun damage and uneven tone\nWhat to expect:\nExpect some tightness, flaking or peeling for several days. Don't pick or scrub the skin, and wear SPF every day.\nGood to know:\n• Stop retinoids and exfoliating acids a few days beforehand\n• Tell Dawn if you're pregnant or nursing, on acne medication, prone to cold sores, or recently sunburned\n• Tell Dawn if you're allergic to aspirin");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 34,
                column: "Description",
                value: "A physician-strength TCA peel that visibly renews aging or uneven skin.\nTCA with additional exfoliating agents, plus probiotics and antioxidants to support and repair the skin.\nBenefits:\n• Smooths fine lines and wrinkles\n• Helps with melasma, pigment and sun damage\n• Improves acne scars\n• Enhances overall skin tone\nWhat to expect:\nExpect some tightness, flaking or peeling for several days. Don't pick or scrub the skin, and wear SPF every day. TCA usually peels more than lighter peels, so plan around events.\nGood to know:\n• Stop retinoids and exfoliating acids a few days beforehand\n• Tell Dawn if you're pregnant or nursing, on acne medication, prone to cold sores, or recently sunburned");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 35,
                column: "Description",
                value: "The original VI Peel to refresh tone and texture, even for sensitive skin.\nA popular medium-depth peel that is quick and very effective.\nBenefits:\n• Improves tone and texture\n• Softens early signs of aging\n• Helps with pigmentation and acne scars\n• Smooths keratosis pilaris and rough patches\nWhat to expect:\nA VI Peel is applied in the studio and finished at home with the aftercare kit instructions. Peeling usually starts around day two or three and lasts a few days.\nGood to know:\n• Stop retinoids and exfoliating acids a few days beforehand\n• Tell Dawn if you're pregnant or nursing, on acne medication, prone to cold sores, or recently sunburned\n• Don't pick or pull peeling skin\n• Daily SPF protects your results");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 36,
                column: "Description",
                value: "VI Peel Advanced, with added support for aging skin and elasticity.\nIt has enhanced collagen support for skin showing loss of firmness, and can also be used as a body peel.\nBenefits:\n• Softens fine lines and wrinkles\n• Helps restore elasticity\n• Improves the look of stretch marks\n• Refines tone and texture\nWhat to expect:\nA VI Peel is applied in the studio and finished at home with the aftercare kit instructions. Peeling usually starts around day two or three and lasts a few days.\nGood to know:\n• Stop retinoids and exfoliating acids a few days beforehand\n• Tell Dawn if you're pregnant or nursing, on acne medication, prone to cold sores, or recently sunburned\n• Don't pick or pull peeling skin\n• Daily SPF protects your results");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 37,
                column: "Description",
                value: "VI Peel Precision Plus, made to fade stubborn discoloration.\nDesigned for pigment concerns that need extra attention.\nBenefits:\n• Targets melasma and sun-induced pigmentation\n• Fades post-inflammatory dark marks\n• Evens out skin tone\n• Brightens dull skin\nWhat to expect:\nA VI Peel is applied in the studio and finished at home with the aftercare kit instructions. Peeling usually starts around day two or three and lasts a few days.\nGood to know:\n• Stop retinoids and exfoliating acids a few days beforehand\n• Tell Dawn if you're pregnant or nursing, on acne medication, prone to cold sores, or recently sunburned\n• Don't pick or pull peeling skin\n• Daily SPF protects your results");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 38,
                column: "Description",
                value: "VI Peel Purify, formulated for active acne and oily, congested skin.\nIt specializes in clearing acne-prone skin while smoothing texture.\nBenefits:\n• Helps clear active breakouts\n• Reduces oiliness and congestion\n• Improves post-acne marks\n• Smoother, clearer complexion\nWhat to expect:\nA VI Peel is applied in the studio and finished at home with the aftercare kit instructions. Peeling usually starts around day two or three and lasts a few days.\nGood to know:\n• Stop retinoids and exfoliating acids a few days beforehand\n• Tell Dawn if you're pregnant or nursing, on acne medication, prone to cold sores, or recently sunburned\n• Don't pick or pull peeling skin\n• Daily SPF protects your results\n• Tell Dawn if you're allergic to aspirin");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 39,
                column: "Description",
                value: "VI Peel Precision with a peptide booster for advanced pigment correction.\nSmart Peptide Technology, a retinoid accelerator and antioxidant brighteners restore skin from within.\nBenefits:\n• Helps reduce melanin formation\n• Stimulates collagen and elastin\n• Promotes rapid cell turnover\n• Calms inflammation\n• Fades pigmentation and textural damage\nWhat to expect:\nA VI Peel is applied in the studio and finished at home with the aftercare kit instructions. Peeling usually starts around day two or three and lasts a few days.\nGood to know:\n• Stop retinoids and exfoliating acids a few days beforehand\n• Tell Dawn if you're pregnant or nursing, on acne medication, prone to cold sores, or recently sunburned\n• Don't pick or pull peeling skin\n• Daily SPF protects your results");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 40,
                column: "Description",
                value: "VI Peel Purify with a peptide booster for acne-prone skin and dark marks.\nPairs the acne-clearing Purify peel with Smart Peptide Technology, a retinoid accelerator and antioxidant brighteners.\nBenefits:\n• Helps clear breakouts and congestion\n• Fades post-acne pigmentation\n• Stimulates collagen and elastin\n• Calms inflammation\n• Promotes healthy cell turnover\nWhat to expect:\nA VI Peel is applied in the studio and finished at home with the aftercare kit instructions. Peeling usually starts around day two or three and lasts a few days.\nGood to know:\n• Stop retinoids and exfoliating acids a few days beforehand\n• Tell Dawn if you're pregnant or nursing, on acne medication, prone to cold sores, or recently sunburned\n• Don't pick or pull peeling skin\n• Daily SPF protects your results");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 41,
                column: "Description",
                value: "A targeted injection that quickly calms painful cystic acne or raised scars.\nKenalog is a corticosteroid used on individual spots.\nOptions:\n• Kenalog 10 helps reduce inflammation and painful cystic acne, starting at $45\n• Kenalog 40 helps flatten keloids and raised scars, starting at $60\nWhat to expect:\nA very small injection directly into the spot. Cysts often settle within a few days.\nGood to know:\n• Possible side effects include temporary dimpling or lightening at the site\n• Tell Dawn about infections, diabetes, pregnancy or steroid sensitivity");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 42,
                column: "Description",
                value: "Three micro-needling sessions bundled at a savings.\nMicro-needling works to tighten, lift and rejuvenate by prompting your skin to build collagen, and it works best as a series.\nBenefits:\n• Softens fine lines and wrinkles\n• Improves acne scars and stretch marks\n• Tighter, smoother texture that builds with each session\n• Saves compared with booking three sessions separately (regular price $774)\nWhat to expect:\nEach visit is a full micro-needling session, spaced about four weeks apart.\nGood to know:\n• Expect redness, similar to a sunburn, for a day or two\n• Tell Dawn about active breakouts, blood thinners, keloid scarring or pregnancy before booking\n• Avoid sun, sweating and harsh products for a few days, and wear SPF");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "A complimentary consultation dedicated to giving new clients a personalized, professional skincare experience. Every individual's skin is unique, and I'm here to help you discover the ideal path to radiant, healthy skin.\nDuring your consultation, I'll take the time to understand your specific skin concerns, goals, and preferences. I'll analyze your skin's current condition and work closely with you to design a customized skincare routine and facial treatment plan tailored to your needs. Whether you're seeking hydration, rejuvenation, or solutions for specific concerns, I'll guide you toward skincare excellence.\nAt Royal Treatment, your skin's well-being is our priority, and I look forward to sharing my expertise with you during this complimentary service.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "An excellent treatment for teen and adult acne, with a deep exfoliation.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "An excellent treatment for teen and adult acne, with a deep exfoliation, plus Blue Light Therapy.\nBenefits of Blue Light:\n• Reduces active acne and blemishes, redness, and inflammation\n• Helps clear breakouts faster\n• Reduces and helps soften the appearance of acne scarring");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "The skin around our eyes is one of the most delicate areas of the face, and it's often the first place to show signs of aging, stress, and fatigue. Dark circles, puffiness, and fine lines can make us look older or more tired than we feel. This treatment uses advanced peptide and collagen technology to target these concerns, helping you achieve brighter, smoother, more youthful-looking eyes.\nThis treatment:\n• Reduces fine lines and wrinkles\n• Minimizes dark circles and puffiness\n• Hydrates and nourishes the delicate skin around the eyes");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "A deep-cleansing and exfoliating treatment that removes impurities from the back.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "A deep pore-cleansing treatment that's great for all skin types.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "A deep pore-cleansing treatment that's great for all skin types. This treatment can also be tailored for men with beards.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 8,
                column: "Description",
                value: "Revitalize your skin from the inside out with the power of Vitamin C. This treatment helps correct signs of sun and environmental damage, including brown spots and rough, uneven skin tone, while stimulating collagen production and increasing elasticity. The result is lighter, brighter, softer skin.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 9,
                column: "Description",
                value: "Revitalize your skin from the inside out with the power of Vitamin C. This treatment helps correct signs of sun and environmental damage, including brown spots and rough, uneven skin tone, while stimulating collagen production and increasing elasticity. The result is lighter, brighter, softer skin. This treatment also includes Yellow Light Therapy.\nBenefits of Yellow Light:\n• Reduces pigmentation\n• Reduces sun damage\n• Reduces age spots\n• Reduces redness\n• Reduces rosacea");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 10,
                column: "Description",
                value: "This advanced treatment smooths, softens, and revitalizes your complexion using plant stem cell technology, instantly smoothing and toning to help regain elasticity and plumpness. After the treatment, your skin is left looking lifted and lustrous.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 11,
                column: "Description",
                value: "This treatment combines a firm skin facial with Red Light Therapy. The firm skin facial smooths, softens, and revitalizes your complexion using plant stem cell technology, instantly smoothing and toning to help regain elasticity and plumpness. After the treatment, your skin is left looking lifted and lustrous.\nBenefits of Red Light:\n• Increases blood flow\n• Reduces inflammation\n• Increases levels of collagen and fibroblasts");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 12,
                column: "Description",
                value: "Indulge in this moisture-infusing facial that nourishes and revitalizes your skin. Powered by antioxidant-rich strawberry and chocolate extracts, this treatment helps soothe inflammation, fight bacteria, and protect against environmental stressors. Enjoy deep hydration, improved radiance, and a smooth, glowing complexion — perfect for anyone craving a sweet escape with serious skin benefits. ✨");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 13,
                column: "Description",
                value: "Smooths, hydrates, and brightens, improving the appearance of fine lines and pigmentation. An antioxidant-rich cocktail of berries provides nutrients that leave the skin silky and rehydrated. Berry good!");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 14,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 15,
                column: "Description",
                value: "Hollywood's best-kept secret! A hyperbaric anion oxygen system that's ideal for all skin types and concerns. Incorporate it with any facial treatment and make it your own.\nThis dome is like no other: O2toDerm uses a one-of-a-kind dome to deliver anion oxygen in an even 1 or 2 liter flow. Anion oxygen is the purest form of oxygen, similar to the air of a deep forest, breathing life into the cells and restoring and revitalizing the skin.\nThe treatment starts with cleansing, exfoliation, and hydration, followed by an oxygen bomb whipping mask rich in antioxidants, vitamins, fruits, and herbs, suitable for all skin types. It also includes an oxygen revitalizing ampoule, which instantly heals, hydrates, and revitalizes the skin for a healthy, luminous glow, and finishes with oxygen moisture energy cream, a light moisturizer for tired and dehydrated skin. The application of pure oxygen pushes vitamins and minerals into the skin.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 16,
                column: "Description",
                value: "Radiofrequency uses gentle heat to stimulate collagen production, helping improve the signs of wrinkles and sagging skin. At age 25, we start to lose collagen in our skin, and the added red light firms the skin by further stimulating collagen production.\nRadiofrequency is a great treatment for anyone 25 and older and improves the tone and texture of the skin. For best results, do a series of at least six treatments spaced two to three weeks apart, followed by monthly maintenance.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 17,
                column: "Description",
                value: "MYOLIFT 600 microcurrent facials are like a gym workout for your face. This treatment uses specific low levels of electricity to stimulate the muscles, collagen, and elastin in your face, lifting it and making it look more rejuvenated.\nBy adding a microcurrent series to your facial regimen, you can expect tighter, clearer, healthier, more hydrated, and more youthful skin. The recommended frequency for professional treatments is once every four to eight weeks, depending on your age and skin condition.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 18,
                column: "Description",
                value: "This treatment is truly in a class of its own. Best of all, it cleans and extracts blackheads, milia, and congestion; infuses serums; exfoliates with combined mechanical and chemical exfoliation; and promotes non-invasive collagen production.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 19,
                column: "Description",
                value: "This treatment is truly in a class of its own. Best of all, it cleans and extracts blackheads, milia, and congestion; infuses serums; exfoliates with combined mechanical and chemical exfoliation; and promotes non-invasive collagen production.\nRadiofrequency adds gentle heat to stimulate collagen production, helping improve the signs of wrinkles and sagging skin. At age 25, we start to lose collagen in our skin, and the added red light firms the skin by further stimulating collagen production.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 20,
                column: "Description",
                value: "Reveal brighter, smoother, clearer skin with this Korean-inspired skin rejuvenation treatment.\nIncludes:\n• Steam facial cleansing\n• Stamping with Korean stem cell solution\n• Stem cell mask\n• Red Light Therapy\nBenefits:\n• Improves uneven tone, dullness, and early signs of aging\n• Smooths texture and softens the look of pores and fine lines\n• Stimulates collagen for firmer, more elastic skin over time\n• Quick, painless treatment, just twice a month\nA series of three is required, spaced two weeks apart. $150 each, or a special of $375 for all three.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 21,
                column: "Description",
                value: "Below are the benefits of each Light Therapy treatment offered. Please have one in mind when booking.\nRed Light:\n• Increases blood flow\n• Reduces inflammation\n• Increases levels of collagen and fibroblasts\n• Improves lines and wrinkles\nBlue Light:\n• Reduces active acne and blemishes, redness, and inflammation\n• Helps clear breakouts faster\n• Reduces and helps soften the appearance of acne scarring\nYellow Light:\n• Reduces pigmentation\n• Reduces sun damage\n• Reduces age spots\n• Reduces redness\n• Reduces rosacea\nInfrared Light:\n• Reduces and counteracts aging\n• Boosts collagen\n• Smooths wrinkles and enhances skin tone\n• Boosts positive skin results");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 22,
                column: "Description",
                value: "A Light Therapy session added to any facial. Please have one in mind when booking.\nRed Light:\n• Increases blood flow\n• Reduces inflammation\n• Increases levels of collagen and fibroblasts\n• Improves lines and wrinkles\nBlue Light:\n• Reduces active acne and blemishes, redness, and inflammation\n• Helps clear breakouts faster\n• Reduces and helps soften the appearance of acne scarring\nYellow Light:\n• Reduces pigmentation\n• Reduces sun damage\n• Reduces age spots\n• Reduces redness\n• Reduces rosacea\nInfrared Light:\n• Reduces and counteracts aging\n• Boosts collagen\n• Smooths wrinkles and enhances skin tone\n• Boosts positive skin results");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 23,
                column: "Description",
                value: "CO₂ Carboxy Therapy is an innovative, non-invasive treatment designed to revitalize and rejuvenate the face and neck. Its proprietary formula stimulates circulation and enhances oxygen delivery to the skin, supporting nutrient absorption and the skin's natural renewal process.\nBenefits:\n• Firming and tightening: improves the appearance of skin elasticity, fine lines, and wrinkles\n• Clarifying and purifying: helps address congestion and improve the appearance of acne-prone skin\n• Brightening and rejuvenating: promotes a brighter, healthier, more radiant complexion\n• Oxygenation and circulation: stimulates blood circulation and supports lymphatic drainage\n• Pore refinement: helps minimize the appearance of enlarged pores and improve overall skin texture\nSuitable for most skin types, CO₂ Carboxy Therapy leaves your skin looking refreshed, revitalized, and naturally radiant, with little to no downtime.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 24,
                column: "Description",
                value: "This treatment reduces the appearance of fine lines and wrinkles while removing uneven skin cells from the outer layer of your skin. Diamond-head tips polish the surface of the skin while stimulating the production of collagen and elastin.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 25,
                column: "Description",
                value: "This treatment reduces the appearance of fine lines and wrinkles while removing uneven skin cells from the outer layer of your skin. Diamond-head tips polish the surface of the skin while stimulating the production of collagen and elastin.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 26,
                column: "Description",
                value: "Micro-needling works to tighten, lift, and rejuvenate the skin. It's effective in reducing fine lines and wrinkles, stretch marks, and acne scars.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 27,
                column: "Description",
                value: "Micro-needling with stem cells includes the V-Tech System, the first advanced cosmeceutical system: an ultra-intensive treatment with exosomes and vegetable stem cells that stimulates skin rejuvenation from the very first application. It also includes tissue regeneration technology.\nExosomes are a skin-boosting biostimulator, creating a liquid biolifting effect that generates more collagen and elastin and stimulates fibroblasts. In the long run, they can restore adipose tissue, speed up wound healing, and repair skin.\nThis treatment stimulates normal skin growth and is perfect for aged skin and scarring. It works to tighten, lift, and rejuvenate the skin and is effective in reducing fine lines, wrinkles, and stretch marks.\nFor best results, 3 treatments spaced 4 weeks apart are recommended. Price reflects a face and neck treatment.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 28,
                column: "Description",
                value: "Advanced Radiofrequency Microneedling uses ultrafine needles and radiofrequency (RF) energy to penetrate the top layer of the skin and trigger the body's natural healing process to regenerate new collagen and elastin. Unlike some other skin revitalization treatments, it can be performed on all skin types, anywhere on the body, any time of year.\n• Stimulates new collagen production for tighter, firmer-looking, younger-acting skin\n• Targets blemishes for a smoother, more radiant complexion\n• Faster healing time and deeper serum penetration than traditional microneedling\nBest results come from 3 treatments spaced 4–6 weeks apart.\nPricing:\n• Under eyes: $195\n• Neck: $275\n• Face and neck: $475");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 29,
                column: "Description",
                value: "Dermaplaning is a controlled exfoliation of the skin using a number 10 surgical blade. It removes the dead and irregular surface layers of skin that contribute to a dull appearance. The procedure is not painful; the sensation compares to running a credit card along your skin. No downtime is required, and it can be combined with chemical peels for a deeper exfoliation. Dermaplaning is performed by a licensed professional and requires training, skill, and knowledge of this specialized technique.\nBenefits:\n• Removes dead skin cells and fine vellus hair (peach fuzz) that can trap dirt, oil, and debris. Hair does not grow back thicker or darker.\n• Softens surface irregularities for a smoother appearance\n• Stimulates collagen and elastin and minimizes sun damage\n• Reduces the appearance of fine lines and wrinkles for smoother, tighter-looking skin\n• Helps clear clogged pores and blackheads, making pores appear smaller\n• Removes barriers so your skincare products penetrate more deeply and work more effectively");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 30,
                column: "Description",
                value: "Dermaplaning is a controlled exfoliation of the skin using a number 10 surgical blade. It removes the dead and irregular surface layers of skin that contribute to a dull appearance. The procedure is not painful; the sensation compares to running a credit card along your skin. No downtime is required.\nBenefits:\n• Removes dead skin cells and fine vellus hair (peach fuzz) that can trap dirt, oil, and debris. Hair does not grow back thicker or darker.\n• Softens surface irregularities for a smoother appearance\n• Stimulates collagen and elastin and minimizes sun damage\n• Reduces the appearance of fine lines and wrinkles for smoother, tighter-looking skin\n• Helps clear clogged pores and blackheads, making pores appear smaller\n• Removes barriers so your skincare products penetrate more deeply and work more effectively");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 31,
                column: "Description",
                value: "High Intensity Focused Ultrasound (HIFU) is a wonderful choice for your skin. As skin matures, the collagen fibers that provide internal support become worn. HIFU energy reaches deep below the surface of your skin to start your body's own natural repair process. Over time, this creates new, healthy, strong collagen and a variety of positive skin changes.\nResponsiveness varies from person to person, and occasionally results are \"subclinical,\" meaning collagen rebuilds on the inside without a visible change on the outside. Over the following 2–3 months, lifting, toning, and tightening continue to build for up to 6 months after the procedure. Results can last 18 months to 2 years, depending on your lifestyle and how well you care for your skin. Some clients benefit from more than one treatment, and touch-ups can be done every 18 months.\nPricing:\n• Eyes and forehead: $250\n• Neck: $300\n• Upper arm: $400\n• Touch-up: $475\n• Abdomen: $550\n• Full face: $600\n• Full face and neck: $750");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 32,
                column: "Description",
                value: "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. This modified Jessner formula delivers a synergy of effective acids designed to reduce the appearance of melasma, freckles, and acne.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 33,
                column: "Description",
                value: "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. It deeply cleanses pores with antiseptic properties and treats oily, congested, and acne-prone skin, helping rejuvenate, smooth, and balance the complexion.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 34,
                column: "Description",
                value: "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. This physician-strength TCA with other exfoliating agents improves the appearance of aging skin, smooths fine lines, and enhances skin tone. Added probiotics and antioxidants support the skin and encourage repair.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 35,
                column: "Description",
                value: "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. Great for tone and texture, sensitive skin, early signs of aging, rough texture, and keratosis pilaris.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 36,
                column: "Description",
                value: "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. Features enhanced collagen support, great for aging skin, fine lines and wrinkles, stretch marks, loss of elasticity, and body peels.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 37,
                column: "Description",
                value: "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. Targets skin discoloration, great for UV-induced pigmentation, sun damage, melasma, and post-inflammatory hyperpigmentation.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 38,
                column: "Description",
                value: "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. Great for active acne and oily skin, this peel specializes in treating acne-prone and congested skin.");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 39,
                column: "Description",
                value: "The future of pigment correction is here. VI Peel Precision + Peptides Booster combats pigmentation with Smart Peptide Technology, a retinoid accelerator, and antioxidant brighteners. This treatment restores skin function from within, helping skin look and act younger and healthier.\n• Effectively reduces melanin formation\n• Stimulates collagen and elastin\n• Promotes rapid cell turnover\n• Calms inflammation\n• Exfoliates and helps diminish pigmentation and textural damage to restore skin to its natural health");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 40,
                column: "Description",
                value: "VI Peel Purify + Peptides Booster pairs the acne-clearing Purify peel with Smart Peptide Technology, a retinoid accelerator, and antioxidant brighteners. This treatment restores skin function from within, helping skin look and act younger and healthier.\n• Effectively reduces melanin formation\n• Stimulates collagen and elastin\n• Promotes rapid cell turnover\n• Calms inflammation\n• Exfoliates and helps diminish pigmentation and textural damage to restore skin to its natural health");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 41,
                column: "Description",
                value: "• Kenalog 10 is great for reducing inflammation and painful cystic acne, starting at $45\n• Kenalog 40 is great for reducing keloids and scarring, starting at $60");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 42,
                column: "Description",
                value: "A package of three micro-needling sessions. Micro-needling works to tighten, lift, and rejuvenate the skin. It's effective in reducing fine lines and wrinkles, stretch marks, and acne scars.");
        }
    }
}
