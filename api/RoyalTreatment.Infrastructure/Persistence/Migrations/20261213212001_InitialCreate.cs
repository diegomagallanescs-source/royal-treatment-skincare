using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RoyalTreatment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "appointments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ConfirmationCode = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    ManageToken = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    FirstName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Phone = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    StartsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TotalMinutes = table.Column<int>(type: "integer", nullable: false),
                    TotalPriceCents = table.Column<int>(type: "integer", nullable: false),
                    TotalPriceFrom = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_appointments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataProtectionKeys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FriendlyName = table.Column<string>(type: "text", nullable: true),
                    Xml = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "schedule_overrides",
                columns: table => new
                {
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    IsClosed = table.Column<bool>(type: "boolean", nullable: false),
                    OpenTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    CloseTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    Note = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_schedule_overrides", x => x.Date);
                });

            migrationBuilder.CreateTable(
                name: "services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Category = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    PriceCents = table.Column<int>(type: "integer", nullable: false),
                    PriceFrom = table.Column<bool>(type: "boolean", nullable: false),
                    IsAddOn = table.Column<bool>(type: "boolean", nullable: false),
                    IsFeatured = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "weekly_hours",
                columns: table => new
                {
                    DayOfWeek = table.Column<int>(type: "integer", nullable: false),
                    IsOpen = table.Column<bool>(type: "boolean", nullable: false),
                    OpenTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    CloseTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_weekly_hours", x => x.DayOfWeek);
                });

            migrationBuilder.CreateTable(
                name: "appointment_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceId = table.Column<int>(type: "integer", nullable: false),
                    ServiceName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    PriceCents = table.Column<int>(type: "integer", nullable: false),
                    PriceFrom = table.Column<bool>(type: "boolean", nullable: false),
                    IsAddOn = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_appointment_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_appointment_items_appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "services",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "DisplayOrder", "DurationMinutes", "IsActive", "IsAddOn", "IsFeatured", "Name", "PriceCents", "PriceFrom", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Consultations", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A complimentary consultation dedicated to giving new clients a personalized, professional skincare experience. Every individual's skin is unique, and I'm here to help you discover the ideal path to radiant, healthy skin.\nDuring your consultation, I'll take the time to understand your specific skin concerns, goals, and preferences. I'll analyze your skin's current condition and work closely with you to design a customized skincare routine and facial treatment plan tailored to your needs. Whether you're seeking hydration, rejuvenation, or solutions for specific concerns, I'll guide you toward skincare excellence.\nAt Royal Treatment, your skin's well-being is our priority, and I look forward to sharing my expertise with you during this complimentary service.", 1, 30, true, false, false, "Skin Consultation", 0, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "An excellent treatment for teen and adult acne, with a deep exfoliation.", 2, 60, true, false, false, "Acne Facial", 8500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "An excellent treatment for teen and adult acne, with a deep exfoliation, plus Blue Light Therapy.\nBenefits of Blue Light:\n• Reduces active acne and blemishes, redness, and inflammation\n• Helps clear breakouts faster\n• Reduces and helps soften the appearance of acne scarring", 3, 90, true, false, true, "Acne Facial with Blue Light Therapy", 12000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, "Add-Ons", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "The skin around our eyes is one of the most delicate areas of the face, and it's often the first place to show signs of aging, stress, and fatigue. Dark circles, puffiness, and fine lines can make us look older or more tired than we feel. This treatment uses advanced peptide and collagen technology to target these concerns, helping you achieve brighter, smoother, more youthful-looking eyes.\nThis treatment:\n• Reduces fine lines and wrinkles\n• Minimizes dark circles and puffiness\n• Hydrates and nourishes the delicate skin around the eyes", 4, 30, true, true, false, "Eye Peptides/Collagen Treatment (Add-on)", 2500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A deep-cleansing and exfoliating treatment that removes impurities from the back.", 5, 60, true, false, false, "Back Acne Treatment", 11000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A deep pore-cleansing treatment that's great for all skin types.", 6, 60, true, false, false, "Cleansing Facial", 9500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A deep pore-cleansing treatment that's great for all skin types. This treatment can also be tailored for men with beards.", 7, 60, true, false, false, "Cleansing Facial for Men", 9500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Revitalize your skin from the inside out with the power of Vitamin C. This treatment helps correct signs of sun and environmental damage, including brown spots and rough, uneven skin tone, while stimulating collagen production and increasing elasticity. The result is lighter, brighter, softer skin.", 8, 60, true, false, false, "Vitamin C Facial", 10000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Revitalize your skin from the inside out with the power of Vitamin C. This treatment helps correct signs of sun and environmental damage, including brown spots and rough, uneven skin tone, while stimulating collagen production and increasing elasticity. The result is lighter, brighter, softer skin. This treatment also includes Yellow Light Therapy.\nBenefits of Yellow Light:\n• Reduces pigmentation\n• Reduces sun damage\n• Reduces age spots\n• Reduces redness\n• Reduces rosacea", 9, 90, true, false, false, "Vitamin C Facial with Yellow Light", 14000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This advanced treatment smooths, softens, and revitalizes your complexion using plant stem cell technology, instantly smoothing and toning to help regain elasticity and plumpness. After the treatment, your skin is left looking lifted and lustrous.", 10, 60, true, false, false, "Firm Skin Facial", 10000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment combines a firm skin facial with Red Light Therapy. The firm skin facial smooths, softens, and revitalizes your complexion using plant stem cell technology, instantly smoothing and toning to help regain elasticity and plumpness. After the treatment, your skin is left looking lifted and lustrous.\nBenefits of Red Light:\n• Increases blood flow\n• Reduces inflammation\n• Increases levels of collagen and fibroblasts", 11, 90, true, false, false, "Firm Skin Facial with Red Light Therapy", 14000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Indulge in this moisture-infusing facial that nourishes and revitalizes your skin. Powered by antioxidant-rich strawberry and chocolate extracts, this treatment helps soothe inflammation, fight bacteria, and protect against environmental stressors. Enjoy deep hydration, improved radiance, and a smooth, glowing complexion — perfect for anyone craving a sweet escape with serious skin benefits. ✨", 12, 60, true, false, false, "Strawberry and Chocolate Facial", 9500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Smooths, hydrates, and brightens, improving the appearance of fine lines and pigmentation. An antioxidant-rich cocktail of berries provides nutrients that leave the skin silky and rehydrated. Berry good!", 13, 60, true, false, false, "Berry Bliss Facial", 10000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 14, 60, true, false, false, "Pumpkin Peel Facial", 10000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hollywood's best-kept secret! A hyperbaric anion oxygen system that's ideal for all skin types and concerns. Incorporate it with any facial treatment and make it your own.\nThis dome is like no other: O2toDerm uses a one-of-a-kind dome to deliver anion oxygen in an even 1 or 2 liter flow. Anion oxygen is the purest form of oxygen, similar to the air of a deep forest, breathing life into the cells and restoring and revitalizing the skin.\nThe treatment starts with cleansing, exfoliation, and hydration, followed by an oxygen bomb whipping mask rich in antioxidants, vitamins, fruits, and herbs, suitable for all skin types. It also includes an oxygen revitalizing ampoule, which instantly heals, hydrates, and revitalizes the skin for a healthy, luminous glow, and finishes with oxygen moisture energy cream, a light moisturizer for tired and dehydrated skin. The application of pure oxygen pushes vitamins and minerals into the skin.", 15, 60, true, false, false, "Oxygen Facial", 11500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Radiofrequency uses gentle heat to stimulate collagen production, helping improve the signs of wrinkles and sagging skin. At age 25, we start to lose collagen in our skin, and the added red light firms the skin by further stimulating collagen production.\nRadiofrequency is a great treatment for anyone 25 and older and improves the tone and texture of the skin. For best results, do a series of at least six treatments spaced two to three weeks apart, followed by monthly maintenance.", 16, 60, true, false, false, "Radiofrequency Facial with Red Light", 11500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MYOLIFT 600 microcurrent facials are like a gym workout for your face. This treatment uses specific low levels of electricity to stimulate the muscles, collagen, and elastin in your face, lifting it and making it look more rejuvenated.\nBy adding a microcurrent series to your facial regimen, you can expect tighter, clearer, healthier, more hydrated, and more youthful skin. The recommended frequency for professional treatments is once every four to eight weeks, depending on your age and skin condition.", 17, 90, true, false, false, "Microcurrent Facial", 16000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment is truly in a class of its own. Best of all, it cleans and extracts blackheads, milia, and congestion; infuses serums; exfoliates with combined mechanical and chemical exfoliation; and promotes non-invasive collagen production.", 18, 60, true, false, false, "Hydrofacial", 11500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment is truly in a class of its own. Best of all, it cleans and extracts blackheads, milia, and congestion; infuses serums; exfoliates with combined mechanical and chemical exfoliation; and promotes non-invasive collagen production.\nRadiofrequency adds gentle heat to stimulate collagen production, helping improve the signs of wrinkles and sagging skin. At age 25, we start to lose collagen in our skin, and the added red light firms the skin by further stimulating collagen production.", 19, 90, true, false, false, "Hydrofacial with Radiofrequency", 14000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, "Facials", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Reveal brighter, smoother, clearer skin with this Korean-inspired skin rejuvenation treatment.\nIncludes:\n• Steam facial cleansing\n• Stamping with Korean stem cell solution\n• Stem cell mask\n• Red Light Therapy\nBenefits:\n• Improves uneven tone, dullness, and early signs of aging\n• Smooths texture and softens the look of pores and fine lines\n• Stimulates collagen for firmer, more elastic skin over time\n• Quick, painless treatment, just twice a month\nA series of three is required, spaced two weeks apart. $150 each, or a special of $375 for all three.", 20, 60, true, false, false, "Glo and Rejuvenate Stamping Facial", 15000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 21, "Light Therapy", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Below are the benefits of each Light Therapy treatment offered. Please have one in mind when booking.\nRed Light:\n• Increases blood flow\n• Reduces inflammation\n• Increases levels of collagen and fibroblasts\n• Improves lines and wrinkles\nBlue Light:\n• Reduces active acne and blemishes, redness, and inflammation\n• Helps clear breakouts faster\n• Reduces and helps soften the appearance of acne scarring\nYellow Light:\n• Reduces pigmentation\n• Reduces sun damage\n• Reduces age spots\n• Reduces redness\n• Reduces rosacea\nInfrared Light:\n• Reduces and counteracts aging\n• Boosts collagen\n• Smooths wrinkles and enhances skin tone\n• Boosts positive skin results", 21, 30, true, false, false, "Light Therapy (Red, Blue, Yellow, Infrared)", 5500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 22, "Add-Ons", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A Light Therapy session added to any facial. Please have one in mind when booking.\nRed Light:\n• Increases blood flow\n• Reduces inflammation\n• Increases levels of collagen and fibroblasts\n• Improves lines and wrinkles\nBlue Light:\n• Reduces active acne and blemishes, redness, and inflammation\n• Helps clear breakouts faster\n• Reduces and helps soften the appearance of acne scarring\nYellow Light:\n• Reduces pigmentation\n• Reduces sun damage\n• Reduces age spots\n• Reduces redness\n• Reduces rosacea\nInfrared Light:\n• Reduces and counteracts aging\n• Boosts collagen\n• Smooths wrinkles and enhances skin tone\n• Boosts positive skin results", 22, 30, true, true, false, "Light Therapy (Add-on to any facial)", 5000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 23, "Advanced Treatments", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "CO₂ Carboxy Therapy is an innovative, non-invasive treatment designed to revitalize and rejuvenate the face and neck. Its proprietary formula stimulates circulation and enhances oxygen delivery to the skin, supporting nutrient absorption and the skin's natural renewal process.\nBenefits:\n• Firming and tightening: improves the appearance of skin elasticity, fine lines, and wrinkles\n• Clarifying and purifying: helps address congestion and improve the appearance of acne-prone skin\n• Brightening and rejuvenating: promotes a brighter, healthier, more radiant complexion\n• Oxygenation and circulation: stimulates blood circulation and supports lymphatic drainage\n• Pore refinement: helps minimize the appearance of enlarged pores and improve overall skin texture\nSuitable for most skin types, CO₂ Carboxy Therapy leaves your skin looking refreshed, revitalized, and naturally radiant, with little to no downtime.", 23, 90, true, false, false, "CO2 Carboxy Therapy", 15000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 24, "Advanced Treatments", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment reduces the appearance of fine lines and wrinkles while removing uneven skin cells from the outer layer of your skin. Diamond-head tips polish the surface of the skin while stimulating the production of collagen and elastin.", 24, 60, true, false, false, "Microdermabrasion with Exfoliation", 10500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 25, "Add-Ons", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment reduces the appearance of fine lines and wrinkles while removing uneven skin cells from the outer layer of your skin. Diamond-head tips polish the surface of the skin while stimulating the production of collagen and elastin.", 25, 30, true, true, false, "Microdermabrasion (Add-on to any facial)", 5500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 26, "Advanced Treatments", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Micro-needling works to tighten, lift, and rejuvenate the skin. It's effective in reducing fine lines and wrinkles, stretch marks, and acne scars.", 26, 90, true, false, false, "Micro-needling", 25800, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 27, "Advanced Treatments", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Micro-needling with stem cells includes the V-Tech System, the first advanced cosmeceutical system: an ultra-intensive treatment with exosomes and vegetable stem cells that stimulates skin rejuvenation from the very first application. It also includes tissue regeneration technology.\nExosomes are a skin-boosting biostimulator, creating a liquid biolifting effect that generates more collagen and elastin and stimulates fibroblasts. In the long run, they can restore adipose tissue, speed up wound healing, and repair skin.\nThis treatment stimulates normal skin growth and is perfect for aged skin and scarring. It works to tighten, lift, and rejuvenate the skin and is effective in reducing fine lines, wrinkles, and stretch marks.\nFor best results, 3 treatments spaced 4 weeks apart are recommended. Price reflects a face and neck treatment.", 27, 90, true, false, false, "Micro-needling with Stem Cells", 35000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 28, "Advanced Treatments", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Advanced Radiofrequency Microneedling uses ultrafine needles and radiofrequency (RF) energy to penetrate the top layer of the skin and trigger the body's natural healing process to regenerate new collagen and elastin. Unlike some other skin revitalization treatments, it can be performed on all skin types, anywhere on the body, any time of year.\n• Stimulates new collagen production for tighter, firmer-looking, younger-acting skin\n• Targets blemishes for a smoother, more radiant complexion\n• Faster healing time and deeper serum penetration than traditional microneedling\nBest results come from 3 treatments spaced 4–6 weeks apart.\nPricing:\n• Under eyes: $195\n• Neck: $275\n• Face and neck: $475", 28, 90, true, false, false, "Advanced Radiofrequency Microneedling", 19500, true, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 29, "Advanced Treatments", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dermaplaning is a controlled exfoliation of the skin using a number 10 surgical blade. It removes the dead and irregular surface layers of skin that contribute to a dull appearance. The procedure is not painful; the sensation compares to running a credit card along your skin. No downtime is required, and it can be combined with chemical peels for a deeper exfoliation. Dermaplaning is performed by a licensed professional and requires training, skill, and knowledge of this specialized technique.\nBenefits:\n• Removes dead skin cells and fine vellus hair (peach fuzz) that can trap dirt, oil, and debris. Hair does not grow back thicker or darker.\n• Softens surface irregularities for a smoother appearance\n• Stimulates collagen and elastin and minimizes sun damage\n• Reduces the appearance of fine lines and wrinkles for smoother, tighter-looking skin\n• Helps clear clogged pores and blackheads, making pores appear smaller\n• Removes barriers so your skincare products penetrate more deeply and work more effectively", 29, 60, true, false, false, "Dermaplaning", 11000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 30, "Add-Ons", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dermaplaning is a controlled exfoliation of the skin using a number 10 surgical blade. It removes the dead and irregular surface layers of skin that contribute to a dull appearance. The procedure is not painful; the sensation compares to running a credit card along your skin. No downtime is required.\nBenefits:\n• Removes dead skin cells and fine vellus hair (peach fuzz) that can trap dirt, oil, and debris. Hair does not grow back thicker or darker.\n• Softens surface irregularities for a smoother appearance\n• Stimulates collagen and elastin and minimizes sun damage\n• Reduces the appearance of fine lines and wrinkles for smoother, tighter-looking skin\n• Helps clear clogged pores and blackheads, making pores appear smaller\n• Removes barriers so your skincare products penetrate more deeply and work more effectively", 30, 30, true, true, false, "Dermaplaning (Add-on to any facial)", 5500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 31, "Advanced Treatments", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "High Intensity Focused Ultrasound (HIFU) is a wonderful choice for your skin. As skin matures, the collagen fibers that provide internal support become worn. HIFU energy reaches deep below the surface of your skin to start your body's own natural repair process. Over time, this creates new, healthy, strong collagen and a variety of positive skin changes.\nResponsiveness varies from person to person, and occasionally results are \"subclinical,\" meaning collagen rebuilds on the inside without a visible change on the outside. Over the following 2–3 months, lifting, toning, and tightening continue to build for up to 6 months after the procedure. Results can last 18 months to 2 years, depending on your lifestyle and how well you care for your skin. Some clients benefit from more than one treatment, and touch-ups can be done every 18 months.\nPricing:\n• Eyes and forehead: $250\n• Neck: $300\n• Upper arm: $400\n• Touch-up: $475\n• Abdomen: $550\n• Full face: $600\n• Full face and neck: $750", 31, 150, true, false, false, "High Intensity Focused Ultrasound", 25000, true, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 32, "Chemical Peels", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. This modified Jessner formula delivers a synergy of effective acids designed to reduce the appearance of melasma, freckles, and acne.", 32, 60, true, false, false, "Jessner Peel", 15200, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 33, "Chemical Peels", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. It deeply cleanses pores with antiseptic properties and treats oily, congested, and acne-prone skin, helping rejuvenate, smooth, and balance the complexion.", 33, 60, true, false, false, "Salicylic Peel", 13000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 34, "Chemical Peels", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. This physician-strength TCA with other exfoliating agents improves the appearance of aging skin, smooths fine lines, and enhances skin tone. Added probiotics and antioxidants support the skin and encourage repair.", 34, 60, true, false, false, "TCA Peel", 15500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 35, "Chemical Peels", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. Great for tone and texture, sensitive skin, early signs of aging, rough texture, and keratosis pilaris.", 35, 60, true, false, false, "VI Peel", 23200, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 36, "Chemical Peels", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. Features enhanced collagen support, great for aging skin, fine lines and wrinkles, stretch marks, loss of elasticity, and body peels.", 36, 60, true, false, false, "VI Peel – Advanced", 25200, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 37, "Chemical Peels", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. Targets skin discoloration, great for UV-induced pigmentation, sun damage, melasma, and post-inflammatory hyperpigmentation.", 37, 60, true, false, false, "VI Peel – Precision Plus", 25200, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 38, "Chemical Peels", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This treatment helps treat and repair sun damage, pigmented skin, acne scars, melasma, lines, and wrinkles. Peels are quick and very effective, with some downtime after each peel. Great for active acne and oily skin, this peel specializes in treating acne-prone and congested skin.", 38, 60, true, false, false, "VI Peel – Purify", 23200, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 39, "Chemical Peels", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "The future of pigment correction is here. VI Peel Precision + Peptides Booster combats pigmentation with Smart Peptide Technology, a retinoid accelerator, and antioxidant brighteners. This treatment restores skin function from within, helping skin look and act younger and healthier.\n• Effectively reduces melanin formation\n• Stimulates collagen and elastin\n• Promotes rapid cell turnover\n• Calms inflammation\n• Exfoliates and helps diminish pigmentation and textural damage to restore skin to its natural health", 39, 60, true, false, false, "VI Peel Precision + Peptides", 25500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 40, "Chemical Peels", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "VI Peel Purify + Peptides Booster pairs the acne-clearing Purify peel with Smart Peptide Technology, a retinoid accelerator, and antioxidant brighteners. This treatment restores skin function from within, helping skin look and act younger and healthier.\n• Effectively reduces melanin formation\n• Stimulates collagen and elastin\n• Promotes rapid cell turnover\n• Calms inflammation\n• Exfoliates and helps diminish pigmentation and textural damage to restore skin to its natural health", 40, 60, true, false, false, "VI Peel Purify + Peptides", 25500, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 41, "Advanced Treatments", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "• Kenalog 10 is great for reducing inflammation and painful cystic acne, starting at $45\n• Kenalog 40 is great for reducing keloids and scarring, starting at $60", 41, 30, true, false, false, "Kenalog 10 or 40", 4500, true, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 42, "Advanced Treatments", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A package of three micro-needling sessions. Micro-needling works to tighten, lift, and rejuvenate the skin. It's effective in reducing fine lines and wrinkles, stretch marks, and acne scars.", 42, 90, true, false, false, "Micro-needling Special, 3 Sessions (Regular Price $774)", 60000, false, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "weekly_hours",
                columns: new[] { "DayOfWeek", "CloseTime", "IsOpen", "OpenTime", "UpdatedAt" },
                values: new object[,]
                {
                    { 0, new TimeOnly(14, 0, 0), false, new TimeOnly(10, 0, 0), new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1, new TimeOnly(19, 0, 0), true, new TimeOnly(11, 0, 0), new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new TimeOnly(18, 0, 0), false, new TimeOnly(10, 0, 0), new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new TimeOnly(19, 0, 0), true, new TimeOnly(11, 0, 0), new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new TimeOnly(18, 0, 0), true, new TimeOnly(10, 0, 0), new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new TimeOnly(18, 0, 0), true, new TimeOnly(10, 0, 0), new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, new TimeOnly(14, 0, 0), true, new TimeOnly(10, 0, 0), new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_appointment_items_AppointmentId",
                table: "appointment_items",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_appointment_items_ServiceId",
                table: "appointment_items",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_appointments_ConfirmationCode",
                table: "appointments",
                column: "ConfirmationCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_appointments_IdempotencyKey",
                table: "appointments",
                column: "IdempotencyKey",
                unique: true,
                filter: "\"IdempotencyKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_appointments_ManageToken",
                table: "appointments",
                column: "ManageToken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_appointments_StartsAt_EndsAt",
                table: "appointments",
                columns: new[] { "StartsAt", "EndsAt" });

            migrationBuilder.CreateIndex(
                name: "IX_services_DisplayOrder",
                table: "services",
                column: "DisplayOrder");

            // ── Double-booking guard (hand-written: EF can't model exclusion constraints) ──
            // The database itself refuses two Booked appointments whose [StartsAt, EndsAt)
            // ranges overlap, even if two requests pass the API check at the same instant.
            // Cancelled appointments are excluded, so cancelling frees the slot immediately.
            migrationBuilder.Sql("""
                ALTER TABLE appointments
                ADD CONSTRAINT ex_appointments_no_overlap
                EXCLUDE USING gist (tstzrange("StartsAt", "EndsAt", '[)') WITH &&)
                WHERE ("Status" = 'Booked');
                """);

            migrationBuilder.Sql("""
                ALTER TABLE appointments
                ADD CONSTRAINT ck_appointments_ends_after_starts CHECK ("EndsAt" > "StartsAt");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE appointments DROP CONSTRAINT IF EXISTS ex_appointments_no_overlap;");
            migrationBuilder.Sql("ALTER TABLE appointments DROP CONSTRAINT IF EXISTS ck_appointments_ends_after_starts;");

            migrationBuilder.DropTable(
                name: "appointment_items");

            migrationBuilder.DropTable(
                name: "DataProtectionKeys");

            migrationBuilder.DropTable(
                name: "schedule_overrides");

            migrationBuilder.DropTable(
                name: "services");

            migrationBuilder.DropTable(
                name: "weekly_hours");

            migrationBuilder.DropTable(
                name: "appointments");
        }
    }
}
