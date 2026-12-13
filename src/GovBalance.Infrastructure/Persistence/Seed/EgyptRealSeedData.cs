namespace GovBalance.Infrastructure.Persistence.Seed;

internal sealed record GovernorateSeedSpec(
    string Name,
    int Pop2023,
    int Pop2024,
    int Pop2025,
    string[] Areas,
    InstitutionSeedSpec[] Institutions,
    double SurgicalSuccessWeight,
    double EducationPassWeight,
    double PoliceResolveWeight,
    double AvgAmbulanceMinutes);

internal sealed record InstitutionSeedSpec(
    string Name,
    string TypeName,
    string AreaName,
    string Address,
    int EstYear,
    int EstMonth,
    int EstDay);

internal static class EgyptRealSeedData
{
    public static readonly GovernorateSeedSpec[] Governorates =
    [
        new("Cairo", 10248000, 10360000, 10480000,
            ["El-Sayeda Zeinab", "El-Abbasiya", "Nasr City", "Maadi", "Heliopolis"],
            [
                new("Kasr Al-Ainy University Hospital", "University Hospital", "El-Sayeda Zeinab", "1 Al-Saray St, El-Manial", 1837, 1, 1),
                new("El-Demerdash University Hospital", "University Hospital", "El-Abbasiya", "56 Ramses St, El-Abbasiya", 1928, 5, 1),
                new("Nasr City Health Insurance Hospital", "General Hospital", "Nasr City", "El-Tayaran St, Nasr City", 1982, 3, 15),
                new("El-Khediweya Secondary School", "Public Secondary School", "El-Sayeda Zeinab", "Port Said St, El-Sayeda Zeinab", 1868, 9, 1),
                new("Maadi STEM High School for Girls", "Public Secondary School", "Maadi", "Zahraa El-Maadi", 2012, 9, 15),
                new("Nasr City 1st Police Station", "Central Police Station", "Nasr City", "Abbas El-Akkad Extension", 1978, 6, 1),
                new("Egyptian Ambulance Organization HQ - Cairo", "Emergency Ambulance Center", "Nasr City", "Autostrad Rd, Nasr City", 2009, 4, 1)
            ],
            0.93, 0.86, 0.72, 8.5),

        new("Giza", 9534000, 9680000, 9820000,
            ["Giza Square", "Dokki", "Mohandessin", "6th of October"],
            [
                new("Om El-Masryeen General Hospital", "General Hospital", "Giza Square", "Salah Salem St, Giza", 1958, 7, 23),
                new("6th of October Central Hospital", "General Hospital", "6th of October", "Central Axis, 6th of October", 2002, 10, 6),
                new("El-Saeedia Secondary School", "Public Secondary School", "Giza Square", "Gamaa St, Giza", 1908, 9, 1),
                new("Dokki Police Station", "Central Police Station", "Dokki", "Tahrir St, Dokki", 1965, 1, 25),
                new("Giza Ambulance Operations Center", "Emergency Ambulance Center", "Mohandessin", "El-Batal Ahmed Abdel Aziz St", 2011, 3, 1)
            ],
            0.91, 0.84, 0.69, 9.2),

        new("Alexandria", 5552000, 5615000, 5680000,
            ["El-Azarita", "Smouha", "El-Amriya"],
            [
                new("Alexandria Main University Hospital (El-Miri)", "University Hospital", "El-Azarita", "Champollion St, El-Azarita", 1938, 1, 1),
                new("Smouha University Emergency Hospital", "University Hospital", "Smouha", "14 May Bridge Rd, Smouha", 2010, 6, 15),
                new("El-Abbasiya Secondary School - Alexandria", "Public Secondary School", "El-Azarita", "Sultan Hussein St", 1924, 9, 1),
                new("Bab Sharqi Police Station", "Central Police Station", "El-Azarita", "Horreya Rd, Bab Sharqi", 1960, 5, 1),
                new("Alexandria Ambulance Center - Smouha", "Emergency Ambulance Center", "Smouha", "Victor Emmanuel Sq, Smouha", 2010, 2, 1)
            ],
            0.92, 0.85, 0.71, 9.0),

        new("Qalyubia", 6162000, 6260000, 6360000,
            ["Banha", "Shubra El-Kheima"],
            [
                new("Banha University Hospital", "University Hospital", "Banha", "Farid Nada St, Banha", 1981, 10, 1),
                new("Banha Secondary School for Boys", "Public Secondary School", "Banha", "El-Shaheed Farid Nada St", 1935, 9, 1),
                new("Banha 1st Police Station", "Central Police Station", "Banha", "El-Vilal District, Banha", 1970, 3, 1),
                new("Qalyubia Ambulance Center - Banha", "Emergency Ambulance Center", "Banha", "Agricultural Rd, Banha", 2012, 1, 15)
            ],
            0.89, 0.81, 0.66, 10.5),

        new("Port Said", 792000, 799000, 806400,
            ["El-Sharq", "El-Arab"],
            [
                new("Al-Salam Port Said Hospital", "Specialized Hospital", "El-Sharq", "23rd of July St, Port Said", 2019, 7, 1),
                new("Port Said Secondary School", "Public Secondary School", "El-Sharq", "Mohamed Ali St", 1932, 9, 1),
                new("El-Sharq Police Station", "Central Police Station", "El-Sharq", "El-Gomhoureya St", 1962, 12, 23),
                new("Port Said Ambulance Center", "Emergency Ambulance Center", "El-Arab", "El-Nasser St, Port Said", 2013, 5, 1)
            ],
            0.91, 0.84, 0.74, 8.2),

        new("Suez", 795000, 806000, 818000,
            ["El-Arbaeen", "Suez District"],
            [
                new("Suez General Hospital", "General Hospital", "Suez District", "El-Geish St, Suez", 1968, 10, 24),
                new("Suez Secondary School", "Public Secondary School", "Suez District", "El-Shohada St, Suez", 1945, 9, 1),
                new("El-Arbaeen Police Station", "Central Police Station", "El-Arbaeen", "El-Arbaeen Sq, Suez", 1974, 4, 1),
                new("Suez Ambulance Center", "Emergency Ambulance Center", "Suez District", "Port Tawfiq Rd, Suez", 2011, 8, 1)
            ],
            0.88, 0.82, 0.70, 9.5),

        new("Damietta", 1630000, 1655000, 1680000,
            ["Damietta City", "New Damietta"],
            [
                new("Damietta General Hospital", "General Hospital", "Damietta City", "Corniche El-Nil, Damietta", 1972, 5, 8),
                new("Damietta Secondary School", "Public Secondary School", "Damietta City", "El-Tahrir St, Damietta", 1940, 9, 1),
                new("Damietta 1st Police Station", "Central Police Station", "Damietta City", "El-Saa Sq, Damietta", 1968, 2, 1),
                new("Damietta Ambulance Center", "Emergency Ambulance Center", "New Damietta", "Central Axis, New Damietta", 2014, 1, 1)
            ],
            0.89, 0.85, 0.73, 9.8),

        new("Dakahlia", 7058000, 7160000, 7260000,
            ["Mansoura", "Talkha"],
            [
                new("Mansoura University Urology & Nephrology Center", "Specialized Hospital", "Mansoura", "El-Gomhoureya St, Mansoura", 1983, 5, 1),
                new("Mansoura University Main Hospital", "University Hospital", "Mansoura", "El-Gomhoureya St, Mansoura", 1962, 10, 1),
                new("El-Mansoura Secondary School", "Public Secondary School", "Mansoura", "El-Geish St, Mansoura", 1919, 9, 1),
                new("Mansoura 1st Police Station", "Central Police Station", "Mansoura", "El-Thawra Sq, Mansoura", 1965, 6, 1),
                new("Dakahlia Ambulance Center - Mansoura", "Emergency Ambulance Center", "Talkha", "Mansoura Ring Rd, Talkha", 2010, 9, 1)
            ],
            0.94, 0.86, 0.70, 10.2),

        new("Sharqia", 7945000, 8060000, 8180000,
            ["Zagazig", "10th of Ramadan"],
            [
                new("Zagazig University Hospital", "University Hospital", "Zagazig", "El-Gamaa St, Zagazig", 1974, 10, 1),
                new("Zagazig Secondary School", "Public Secondary School", "Zagazig", "Farouk St, Zagazig", 1928, 9, 1),
                new("Zagazig 1st Police Station", "Central Police Station", "Zagazig", "El-Montazah, Zagazig", 1969, 4, 1),
                new("Sharqia Ambulance Center - Zagazig", "Emergency Ambulance Center", "Zagazig", "El-Qawmia St, Zagazig", 2011, 5, 1)
            ],
            0.89, 0.82, 0.67, 11.4),

        new("Gharbia", 5455000, 5525000, 5595000,
            ["Tanta", "El-Mahalla El-Kubra"],
            [
                new("Tanta University Hospital", "University Hospital", "Tanta", "El-Geish St, Tanta", 1969, 10, 1),
                new("El-Mahalla General Hospital", "General Hospital", "El-Mahalla El-Kubra", "Shoukry El-Kuwatli St", 1955, 3, 1),
                new("Tanta Secondary School", "Public Secondary School", "Tanta", "El-Bahr St, Tanta", 1922, 9, 1),
                new("Tanta 1st Police Station", "Central Police Station", "Tanta", "El-Sayed El-Badawi Sq, Tanta", 1963, 7, 1),
                new("Gharbia Ambulance Center - Tanta", "Emergency Ambulance Center", "Tanta", "Tanta-Cairo Agricultural Rd", 2012, 2, 1)
            ],
            0.90, 0.83, 0.68, 10.8),

        new("Kafr El-Sheikh", 3712000, 3765000, 3815000,
            ["Kafr El-Sheikh City", "Desouk"],
            [
                new("Kafr El-Sheikh University Hospital", "University Hospital", "Kafr El-Sheikh City", "El-Geish St, Kafr El-Sheikh", 2016, 4, 1),
                new("Kafr El-Sheikh Secondary School", "Public Secondary School", "Kafr El-Sheikh City", "El-Nabawi El-Mohandes St", 1952, 9, 1),
                new("Kafr El-Sheikh Police Station", "Central Police Station", "Kafr El-Sheikh City", "El-Gomhoureya St", 1971, 11, 4),
                new("Kafr El-Sheikh Ambulance Center", "Emergency Ambulance Center", "Kafr El-Sheikh City", "International Coastal Rd", 2013, 3, 1)
            ],
            0.87, 0.81, 0.66, 12.1),

        new("Beheira", 6920000, 7030000, 7140000,
            ["Damanhour", "Kafr El-Dawar"],
            [
                new("Damanhour National Medical Institute", "Specialized Hospital", "Damanhour", "El-Gomhoureya St, Damanhour", 1966, 9, 19),
                new("Damanhour Secondary School", "Public Secondary School", "Damanhour", "Abdel Salam El-Shazly St", 1931, 9, 1),
                new("Damanhour Police Station", "Central Police Station", "Damanhour", "El-Saa Sq, Damanhour", 1967, 1, 1),
                new("Beheira Ambulance Center - Damanhour", "Emergency Ambulance Center", "Damanhour", "Cairo-Alexandria Agricultural Rd", 2012, 6, 1)
            ],
            0.88, 0.80, 0.65, 11.8),

        new("Ismailia", 1465000, 1490000, 1515000,
            ["Ismailia City", "Fayed"],
            [
                new("Ismailia Medical Complex (Suez Canal Univ.)", "University Hospital", "Ismailia City", "Ring Rd, Ismailia", 1986, 10, 1),
                new("Ismailia STEM High School", "Public Secondary School", "Ismailia City", "New Technology Valley", 2015, 9, 1),
                new("Ismailia 1st Police Station", "Central Police Station", "Ismailia City", "El-Sultan Hussein St", 1975, 1, 25),
                new("Ismailia Ambulance Center", "Emergency Ambulance Center", "Ismailia City", "El-Sheikh Zayed District", 2011, 10, 1)
            ],
            0.91, 0.85, 0.72, 9.4),

        new("Menoufia", 4740000, 4815000, 4890000,
            ["Shibin El-Kom", "Sadat City"],
            [
                new("Menoufia University Hospital", "University Hospital", "Shibin El-Kom", "Gamal Abdel Nasser St, Shibin El-Kom", 1988, 6, 13),
                new("El-Masai El-Mashkoura Secondary School", "Public Secondary School", "Shibin El-Kom", "El-Galaa St, Shibin El-Kom", 1910, 9, 1),
                new("Shibin El-Kom Police Station", "Central Police Station", "Shibin El-Kom", "El-Bahr St, Shibin El-Kom", 1964, 6, 13),
                new("Menoufia Ambulance Center", "Emergency Ambulance Center", "Shibin El-Kom", "Bagour Rd, Shibin El-Kom", 2012, 4, 1)
            ],
            0.89, 0.84, 0.69, 10.9),

        new("Beni Suef", 3625000, 3700000, 3775000,
            ["Beni Suef City", "El-Wasta"],
            [
                new("Beni Suef University Hospital", "University Hospital", "Beni Suef City", "Salah Salem St, Beni Suef", 2005, 10, 1),
                new("Beni Suef Secondary School", "Public Secondary School", "Beni Suef City", "Ahmed Orabi St, Beni Suef", 1938, 9, 1),
                new("Beni Suef Police Station", "Central Police Station", "Beni Suef City", "El-Madina El-Monawara St", 1970, 3, 15),
                new("Beni Suef Ambulance Center", "Emergency Ambulance Center", "Beni Suef City", "Corniche El-Nil, Beni Suef", 2013, 1, 1)
            ],
            0.86, 0.78, 0.64, 12.6),

        new("Fayoum", 4115000, 4205000, 4295000,
            ["Fayoum City", "Sinnuris"],
            [
                new("Fayoum University Hospital", "University Hospital", "Fayoum City", "Gamal Abdel Nasser St, Fayoum", 2006, 9, 1),
                new("Fayoum Secondary School", "Public Secondary School", "Fayoum City", "El-Horreya St, Fayoum", 1942, 9, 1),
                new("Fayoum 1st Police Station", "Central Police Station", "Fayoum City", "El-Sawaki Sq, Fayoum", 1968, 3, 15),
                new("Fayoum Ambulance Center", "Emergency Ambulance Center", "Fayoum City", "Cairo-Fayoum Desert Rd", 2012, 7, 1)
            ],
            0.85, 0.77, 0.63, 13.0),

        new("Minya", 6348000, 6480000, 6620000,
            ["Minya City", "Mallawi"],
            [
                new("Minya University Hospital", "University Hospital", "Minya City", "Corniche El-Nil, Minya", 1984, 3, 18),
                new("Minya Secondary School", "Public Secondary School", "Minya City", "Saad Zaghloul St, Minya", 1930, 9, 1),
                new("Minya 1st Police Station", "Central Police Station", "Minya City", "El-Mahatta Sq, Minya", 1966, 3, 18),
                new("Minya Ambulance Center", "Emergency Ambulance Center", "Minya City", "New Minya Axis", 2011, 11, 1)
            ],
            0.86, 0.78, 0.64, 12.8),

        new("Assiut", 5120000, 5240000, 5360000,
            ["Assiut City", "Dayrout"],
            [
                new("Assiut University Main Hospital", "University Hospital", "Assiut City", "Assiut University Campus", 1960, 10, 1),
                new("Assiut Secondary School", "Public Secondary School", "Assiut City", "El-Gomhoureya St, Assiut", 1925, 9, 1),
                new("Assiut 1st Police Station", "Central Police Station", "Assiut City", "El-Mahatta Sq, Assiut", 1965, 4, 18),
                new("Assiut Ambulance Center", "Emergency Ambulance Center", "Assiut City", "El-Hilali St, Assiut", 2010, 5, 1)
            ],
            0.90, 0.80, 0.65, 12.0),

        new("Sohag", 5768000, 5900000, 6030000,
            ["Sohag City", "Girga"],
            [
                new("Sohag University Hospital", "University Hospital", "Sohag City", "El-Gamaa St, Sohag", 1995, 10, 1),
                new("Sohag Secondary School", "Public Secondary School", "Sohag City", "El-Gomhoureya St, Sohag", 1936, 9, 1),
                new("Sohag 1st Police Station", "Central Police Station", "Sohag City", "El-Thaqafa Sq, Sohag", 1969, 4, 10),
                new("Sohag Ambulance Center", "Emergency Ambulance Center", "Sohag City", "Akhmin Bridge Rd, Sohag", 2012, 8, 1)
            ],
            0.85, 0.77, 0.62, 13.4),

        new("Qena", 3645000, 3720000, 3795000,
            ["Qena City", "Nag Hammadi"],
            [
                new("Qena University Hospital (South Valley Univ.)", "University Hospital", "Qena City", "South Valley Campus, Qena", 2008, 3, 3),
                new("Qena Secondary School", "Public Secondary School", "Qena City", "El-Gamil St, Qena", 1941, 9, 1),
                new("Qena Police Station", "Central Police Station", "Qena City", "El-Saa Sq, Qena", 1971, 3, 3),
                new("Qena Ambulance Center", "Emergency Ambulance Center", "Qena City", "Qena-Safaga Rd", 2013, 6, 1)
            ],
            0.85, 0.78, 0.63, 13.8),

        new("Aswan", 1662000, 1685000, 1710000,
            ["Aswan City", "Kom Ombo"],
            [
                new("Aswan University Hospital", "University Hospital", "Aswan City", "El-Akkad St, Aswan", 1995, 1, 15),
                new("Magdi Yacoub Heart Foundation - Aswan", "Specialized Hospital", "Aswan City", "Kasr El-Hagar St, Aswan", 2009, 4, 1),
                new("Aswan Secondary School", "Public Secondary School", "Aswan City", "Abtal El-Tahrir St, Aswan", 1944, 9, 1),
                new("Aswan 1st Police Station", "Central Police Station", "Aswan City", "Corniche El-Nil, Aswan", 1968, 1, 15),
                new("Aswan Ambulance Center", "Emergency Ambulance Center", "Aswan City", "Sadat Rd, Aswan", 2011, 2, 1)
            ],
            0.93, 0.81, 0.67, 13.5),

        new("Luxor", 1412000, 1440000, 1470000,
            ["Luxor City", "Esna"],
            [
                new("Al-Karnak International Hospital - Luxor", "Specialized Hospital", "Luxor City", "Corniche El-Nil, Luxor", 2020, 2, 1),
                new("Luxor Secondary School", "Public Secondary School", "Luxor City", "Television St, Luxor", 1948, 9, 1),
                new("Luxor Police Station", "Central Police Station", "Luxor City", "El-Mahatta Sq, Luxor", 1972, 11, 4),
                new("Luxor Ambulance Center", "Emergency Ambulance Center", "Luxor City", "Airport Rd, Luxor", 2012, 3, 1)
            ],
            0.90, 0.80, 0.69, 12.2),

        new("Red Sea", 406000, 414000, 422100,
            ["Hurghada", "Safaga"],
            [
                new("Hurghada General Hospital", "General Hospital", "Hurghada", "El-Nasr St, Hurghada", 1988, 1, 22),
                new("Hurghada Secondary School", "Public Secondary School", "Hurghada", "El-Dahar, Hurghada", 1979, 9, 1),
                new("Hurghada 1st Police Station", "Central Police Station", "Hurghada", "El-Dahar Sq, Hurghada", 1982, 1, 22),
                new("Red Sea Ambulance Center - Hurghada", "Emergency Ambulance Center", "Hurghada", "Airport Rd, Hurghada", 2010, 6, 1)
            ],
            0.86, 0.81, 0.71, 16.5),

        new("New Valley", 268000, 273000, 278200,
            ["El-Kharga", "El-Dakhla"],
            [
                new("El-Kharga General Hospital", "General Hospital", "El-Kharga", "Gamal Abdel Nasser St, El-Kharga", 1976, 10, 3),
                new("El-Kharga Secondary School", "Public Secondary School", "El-Kharga", "El-Nasser St, El-Kharga", 1966, 9, 1),
                new("El-Kharga Police Station", "Central Police Station", "El-Kharga", "El-Shohada Sq, El-Kharga", 1973, 10, 3),
                new("New Valley Ambulance Center", "Emergency Ambulance Center", "El-Kharga", "Assiut-Kharga Rd", 2013, 10, 3)
            ],
            0.82, 0.79, 0.70, 21.0),

        new("Matrouh", 562000, 584000, 606600,
            ["Marsa Matrouh", "El-Alamein"],
            [
                new("Matrouh General Hospital", "General Hospital", "Marsa Matrouh", "Alexandria St, Marsa Matrouh", 1980, 8, 24),
                new("El-Alamein Model Hospital", "Specialized Hospital", "El-Alamein", "International Coastal Rd, El-Alamein", 2018, 8, 1),
                new("Marsa Matrouh Secondary School", "Public Secondary School", "Marsa Matrouh", "El-Galaa St, Marsa Matrouh", 1972, 9, 1),
                new("Matrouh Police Station", "Central Police Station", "Marsa Matrouh", "El-Corniche, Marsa Matrouh", 1975, 8, 24),
                new("Matrouh Ambulance Center", "Emergency Ambulance Center", "Marsa Matrouh", "Alexandria-Matrouh Rd", 2012, 8, 24)
            ],
            0.84, 0.76, 0.68, 18.5),

        new("North Sinai", 464000, 473000, 481500,
            ["El-Arish", "Bir El-Abd"],
            [
                new("El-Arish General Hospital", "General Hospital", "El-Arish", "23rd of July St, El-Arish", 1984, 4, 25),
                new("El-Arish Secondary School", "Public Secondary School", "El-Arish", "El-Bahr St, El-Arish", 1981, 9, 1),
                new("El-Arish 1st Police Station", "Central Police Station", "El-Arish", "El-Refaie Sq, El-Arish", 1982, 4, 25),
                new("North Sinai Ambulance Center", "Emergency Ambulance Center", "El-Arish", "El-Masaid, El-Arish", 2013, 4, 25)
            ],
            0.83, 0.75, 0.66, 17.8),

        new("South Sinai", 116500, 118600, 120700,
            ["El-Tor", "Sharm El-Sheikh"],
            [
                new("Sharm El-Sheikh International Hospital", "Specialized Hospital", "Sharm El-Sheikh", "El-Salam Rd, Sharm El-Sheikh", 2002, 3, 19),
                new("El-Tor General Hospital", "General Hospital", "El-Tor", "El-Tor Corniche", 1985, 3, 19),
                new("El-Tor Secondary School", "Public Secondary School", "El-Tor", "El-Mansheya, El-Tor", 1983, 9, 1),
                new("Sharm El-Sheikh Police Station", "Central Police Station", "Sharm El-Sheikh", "Nabq Bay Rd, Sharm El-Sheikh", 1995, 3, 19),
                new("South Sinai Ambulance Center", "Emergency Ambulance Center", "Sharm El-Sheikh", "Peace Rd, Sharm El-Sheikh", 2011, 3, 19)
            ],
            0.88, 0.80, 0.73, 16.0)
    ];
}
