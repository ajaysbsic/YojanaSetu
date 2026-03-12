using Microsoft.EntityFrameworkCore;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Persistence.Seeding;

public static class SchemeSeeder
{
    public static async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
    {
        var existingSchemeNames = (await dbContext.Schemes
                .Select(s => s.NameEnglish)
                .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var schemes = GetSampleSchemes()
            .Where(s => !existingSchemeNames.Contains(s.NameEnglish))
            .ToList();

        if (schemes.Count == 0)
        {
            return;
        }

        await dbContext.Schemes.AddRangeAsync(schemes, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static List<Scheme> GetSampleSchemes()
    {
        var createdAt = DateTime.UtcNow;

        return
        [
            new Scheme
            {
                Id = Guid.NewGuid(), NameEnglish = "PM Kisan", NameHindi = "प्रधानमंत्री किसान सम्मान निधि",
                DescriptionEnglish = "Income support for eligible farmer families.",
                DescriptionHindi = "पात्र किसान परिवारों के लिए आय सहायता।",
                BenefitsEnglish = "Financial assistance in three installments.",
                BenefitsHindi = "तीन किस्तों में वित्तीय सहायता।",
                MinAge = 18, MaxAge = 100, MinIncome = 0, MaxIncome = 1000000,
                Gender = "Any", Category = "All", IsFarmer = true, State = "All",
                ApplyUrl = "https://pmkisan.gov.in", CreatedAt = createdAt
            },
            new Scheme
            {
                Id = Guid.NewGuid(), NameEnglish = "PM Awas Yojana", NameHindi = "प्रधानमंत्री आवास योजना",
                DescriptionEnglish = "Affordable housing support for eligible citizens.",
                DescriptionHindi = "पात्र नागरिकों के लिए किफायती आवास सहायता।",
                BenefitsEnglish = "Subsidy and support for house construction/purchase.",
                BenefitsHindi = "घर निर्माण/खरीद के लिए सब्सिडी और सहायता।",
                MinAge = 18, MaxAge = 100, MinIncome = 0, MaxIncome = 1800000,
                Gender = "Any", Category = "All", State = "All",
                ApplyUrl = "https://pmaymis.gov.in", CreatedAt = createdAt
            },
            new Scheme
            {
                Id = Guid.NewGuid(), NameEnglish = "Sukanya Samriddhi Yojana", NameHindi = "सुकन्या समृद्धि योजना",
                DescriptionEnglish = "Savings scheme for the girl child.",
                DescriptionHindi = "बालिका के लिए बचत योजना।",
                BenefitsEnglish = "High-interest savings and tax benefits.",
                BenefitsHindi = "उच्च ब्याज बचत और कर लाभ।",
                MinAge = 0, MaxAge = 10, MinIncome = 0, MaxIncome = 10000000,
                Gender = "Female", Category = "All", State = "All",
                ApplyUrl = "https://www.nsiindia.gov.in", CreatedAt = createdAt
            },
            new Scheme
            {
                Id = Guid.NewGuid(), NameEnglish = "Ayushman Bharat", NameHindi = "आयुष्मान भारत",
                DescriptionEnglish = "Health insurance cover for eligible families.",
                DescriptionHindi = "पात्र परिवारों के लिए स्वास्थ्य बीमा कवर।",
                BenefitsEnglish = "Hospitalization cover up to defined limits.",
                BenefitsHindi = "निर्धारित सीमा तक अस्पताल में भर्ती कवर।",
                MinAge = 0, MaxAge = 120, MinIncome = 0, MaxIncome = 500000,
                Gender = "Any", Category = "All", State = "All",
                ApplyUrl = "https://pmjay.gov.in", CreatedAt = createdAt
            },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "National Scholarship Portal", NameHindi = "राष्ट्रीय छात्रवृत्ति पोर्टल", DescriptionEnglish = "Scholarships for students.", DescriptionHindi = "छात्रों के लिए छात्रवृत्ति।", BenefitsEnglish = "Tuition and maintenance support.", BenefitsHindi = "शुल्क और भत्ता सहायता।", MinAge = 10, MaxAge = 35, MinIncome = 0, MaxIncome = 800000, Gender = "Any", Category = "All", IsStudent = true, State = "All", ApplyUrl = "https://scholarships.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "Stand-Up India", NameHindi = "स्टैंड-अप इंडिया", DescriptionEnglish = "Bank loans for entrepreneurs.", DescriptionHindi = "उद्यमियों के लिए बैंक ऋण।", BenefitsEnglish = "Loans for new enterprises.", BenefitsHindi = "नए उद्यमों के लिए ऋण।", MinAge = 18, MaxAge = 65, MinIncome = 0, MaxIncome = 10000000, Gender = "Any", Category = "All", IsBusinessOwner = true, State = "All", ApplyUrl = "https://www.standupmitra.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "Mudra Yojana", NameHindi = "मुद्रा योजना", DescriptionEnglish = "Micro-credit support for businesses.", DescriptionHindi = "व्यवसायों के लिए सूक्ष्म ऋण सहायता।", BenefitsEnglish = "Shishu, Kishore and Tarun loan categories.", BenefitsHindi = "शिशु, किशोर और तरुण ऋण श्रेणियां।", MinAge = 18, MaxAge = 65, MinIncome = 0, MaxIncome = 10000000, Gender = "Any", Category = "All", IsBusinessOwner = true, State = "All", ApplyUrl = "https://www.mudra.org.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "Kisan Credit Card", NameHindi = "किसान क्रेडिट कार्ड", DescriptionEnglish = "Credit access for farmers.", DescriptionHindi = "किसानों के लिए ऋण सुविधा।", BenefitsEnglish = "Working capital and crop loan support.", BenefitsHindi = "कार्यशील पूंजी और फसल ऋण सहायता।", MinAge = 18, MaxAge = 75, MinIncome = 0, MaxIncome = 10000000, Gender = "Any", Category = "All", IsFarmer = true, State = "All", ApplyUrl = "https://www.myscheme.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "PM Fasal Bima Yojana", NameHindi = "प्रधानमंत्री फसल बीमा योजना", DescriptionEnglish = "Crop insurance for farmers.", DescriptionHindi = "किसानों के लिए फसल बीमा।", BenefitsEnglish = "Insurance against crop losses.", BenefitsHindi = "फसल नुकसान के विरुद्ध बीमा।", MinAge = 18, MaxAge = 100, MinIncome = 0, MaxIncome = 10000000, Gender = "Any", Category = "All", IsFarmer = true, State = "All", ApplyUrl = "https://pmfby.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "National Social Assistance Programme", NameHindi = "राष्ट्रीय सामाजिक सहायता कार्यक्रम", DescriptionEnglish = "Social assistance for vulnerable groups.", DescriptionHindi = "कमजोर वर्गों के लिए सामाजिक सहायता।", BenefitsEnglish = "Pension and support schemes.", BenefitsHindi = "पेंशन और सहायता योजनाएं।", MinAge = 18, MaxAge = 120, MinIncome = 0, MaxIncome = 200000, Gender = "Any", Category = "All", State = "All", ApplyUrl = "https://nsap.nic.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "PM Ujjwala Yojana", NameHindi = "प्रधानमंत्री उज्ज्वला योजना", DescriptionEnglish = "LPG connection support.", DescriptionHindi = "एलपीजी कनेक्शन सहायता।", BenefitsEnglish = "Free/subsidized LPG connection.", BenefitsHindi = "मुफ्त/सब्सिडी एलपीजी कनेक्शन।", MinAge = 18, MaxAge = 100, MinIncome = 0, MaxIncome = 300000, Gender = "Female", Category = "All", State = "All", ApplyUrl = "https://www.pmuy.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "PM Jan Dhan Yojana", NameHindi = "प्रधानमंत्री जन धन योजना", DescriptionEnglish = "Financial inclusion bank account scheme.", DescriptionHindi = "वित्तीय समावेशन बैंक खाता योजना।", BenefitsEnglish = "Zero-balance account with benefits.", BenefitsHindi = "शून्य बैलेंस खाता और लाभ।", MinAge = 10, MaxAge = 100, MinIncome = 0, MaxIncome = 10000000, Gender = "Any", Category = "All", State = "All", ApplyUrl = "https://www.pmjdy.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "Atal Pension Yojana", NameHindi = "अटल पेंशन योजना", DescriptionEnglish = "Pension scheme for unorganized sector.", DescriptionHindi = "असंगठित क्षेत्र के लिए पेंशन योजना।", BenefitsEnglish = "Guaranteed pension after 60 years.", BenefitsHindi = "60 वर्ष के बाद सुनिश्चित पेंशन।", MinAge = 18, MaxAge = 40, MinIncome = 0, MaxIncome = 10000000, Gender = "Any", Category = "All", State = "All", ApplyUrl = "https://www.npscra.nsdl.co.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "PM SVANidhi", NameHindi = "पीएम स्वनिधि", DescriptionEnglish = "Working capital loans for street vendors.", DescriptionHindi = "स्ट्रीट वेंडर्स के लिए कार्यशील पूंजी ऋण।", BenefitsEnglish = "Collateral-free loans and incentives.", BenefitsHindi = "बिना जमानत ऋण और प्रोत्साहन।", MinAge = 18, MaxAge = 65, MinIncome = 0, MaxIncome = 10000000, Gender = "Any", Category = "All", IsBusinessOwner = true, State = "All", ApplyUrl = "https://pmsvanidhi.mohua.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "Deendayal Antyodaya Yojana", NameHindi = "दीनदयाल अंत्योदय योजना", DescriptionEnglish = "Livelihood mission for urban and rural poor.", DescriptionHindi = "शहरी और ग्रामीण गरीबों के लिए आजीविका मिशन।", BenefitsEnglish = "Self-help group and skill support.", BenefitsHindi = "स्वयं सहायता समूह और कौशल सहायता।", MinAge = 18, MaxAge = 60, MinIncome = 0, MaxIncome = 300000, Gender = "Any", Category = "All", State = "All", ApplyUrl = "https://aajeevika.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "National Disability Pension", NameHindi = "राष्ट्रीय दिव्यांग पेंशन", DescriptionEnglish = "Support for persons with disabilities.", DescriptionHindi = "दिव्यांगजनों के लिए सहायता।", BenefitsEnglish = "Monthly pension assistance.", BenefitsHindi = "मासिक पेंशन सहायता।", MinAge = 18, MaxAge = 120, MinIncome = 0, MaxIncome = 200000, Gender = "Any", Category = "All", IsDisabled = true, State = "All", ApplyUrl = "https://nsap.nic.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "Rajasthan Student Laptop Scheme", NameHindi = "राजस्थान छात्र लैपटॉप योजना", DescriptionEnglish = "Device support for meritorious students.", DescriptionHindi = "मेधावी छात्रों के लिए डिवाइस सहायता।", BenefitsEnglish = "Laptop assistance for eligible students.", BenefitsHindi = "पात्र छात्रों को लैपटॉप सहायता।", MinAge = 15, MaxAge = 25, MinIncome = 0, MaxIncome = 800000, Gender = "Any", Category = "All", IsStudent = true, State = "Rajasthan", ApplyUrl = "https://rajasthan.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "Karnataka Raitha Siri", NameHindi = "कर्नाटक ರೈತ ಸಿರಿ", DescriptionEnglish = "Support initiative for farmers in Karnataka.", DescriptionHindi = "कर्नाटक में किसानों के लिए सहायता पहल।", BenefitsEnglish = "Direct support and agricultural assistance.", BenefitsHindi = "प्रत्यक्ष सहायता और कृषि सहयोग।", MinAge = 18, MaxAge = 100, MinIncome = 0, MaxIncome = 1000000, Gender = "Any", Category = "All", IsFarmer = true, State = "Karnataka", ApplyUrl = "https://www.karnataka.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "Tamil Nadu Marriage Assistance", NameHindi = "तमिलनाडु विवाह सहायता योजना", DescriptionEnglish = "Marriage assistance for eligible women.", DescriptionHindi = "पात्र महिलाओं के लिए विवाह सहायता।", BenefitsEnglish = "Financial grant for marriage support.", BenefitsHindi = "विवाह सहायता हेतु वित्तीय अनुदान।", MinAge = 18, MaxAge = 40, MinIncome = 0, MaxIncome = 300000, Gender = "Female", Category = "All", State = "Tamil Nadu", ApplyUrl = "https://www.tn.gov.in", CreatedAt = createdAt },
            new Scheme { Id = Guid.NewGuid(), NameEnglish = "Maharashtra EBC Scholarship", NameHindi = "महाराष्ट्र ईबीसी छात्रवृत्ति", DescriptionEnglish = "Scholarship for economically backward students.", DescriptionHindi = "आर्थिक रूप से कमजोर छात्रों के लिए छात्रवृत्ति।", BenefitsEnglish = "Tuition fee reimbursement support.", BenefitsHindi = "शुल्क प्रतिपूर्ति सहायता।", MinAge = 16, MaxAge = 30, MinIncome = 0, MaxIncome = 800000, Gender = "Any", Category = "All", IsStudent = true, State = "Maharashtra", ApplyUrl = "https://mahadbt.maharashtra.gov.in", CreatedAt = createdAt }
        ];
    }
}
