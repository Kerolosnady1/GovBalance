import React, { createContext, useContext, useState, useEffect } from 'react';

type Language = 'en' | 'ar';
type Theme = 'light' | 'dark';

interface SettingsContextType {
  language: Language;
  theme: Theme;
  setLanguage: (lang: Language) => void;
  setTheme: (theme: Theme) => void;
  t: (key: string) => string;
  translateGov: (name: string) => string;
  translateTerm: (term: string) => string;
  isRtl: boolean;
}

const governorateTranslationsAr: Record<string, string> = {
  'Cairo': 'القاهرة',
  'Giza': 'الجيزة',
  'Alexandria': 'الإسكندرية',
  'Qalyubia': 'القليوبية',
  'Port Said': 'بورسعيد',
  'Suez': 'السويس',
  'Damietta': 'دمياط',
  'Dakahlia': 'الدقهلية',
  'Sharqia': 'الشرقية',
  'Gharbia': 'الغربية',
  'Kafr El-Sheikh': 'كفر الشيخ',
  'Beheira': 'البحيرة',
  'Ismailia': 'الإسماعيلية',
  'Menoufia': 'المنوفية',
  'Beni Suef': 'بني سويف',
  'Fayoum': 'الفيوم',
  'Minya': 'المنيا',
  'Assiut': 'أسيوط',
  'Sohag': 'سوهاج',
  'Qena': 'قنا',
  'Aswan': 'أسوان',
  'Luxor': 'الأقصر',
  'Red Sea': 'البحر الأحمر',
  'New Valley': 'الوادي الجديد',
  'Matrouh': 'مطروح',
  'North Sinai': 'شمال سيناء',
  'South Sinai': 'جنوب سيناء'
};

const termTranslationsAr: Record<string, string> = {
  // Sectors & Institution Types
  'Healthcare': 'الرعاية الصحية',
  'Education': 'التعليم',
  'Security': 'الأمن',
  'Ambulance': 'الإسعاف',
  'General Hospital': 'مستشفى عام',
  'University Hospital': 'مستشفى جامعي',
  'Specialized Hospital': 'مستشفى متخصص',
  'Public Secondary School': 'مدرسة ثانوية حكومية',
  'Central Police Station': 'قسم شرطة مركزي',
  'Emergency Ambulance Center': 'مركز إسعاف طوارئ',
  // User Roles
  'Super Admin': 'مدير النظام الأعلى',
  'National Administrator': 'مدير قومي',
  'Governorate Administrator': 'مدير محافظة',
  'Institution Manager': 'مدير مؤسسة',
  'Data Entry Officer': 'مسؤول إدخال بيانات',
  'Analyst / Viewer': 'محلل ومراقب',
  // Common Statuses & Indicators
  'Successful': 'ناجحة',
  'Unsuccessful': 'غير ناجحة',
  'Under Follow-up': 'تحت المتابعة',
  'Pass': 'ناجح',
  'Fail': 'راسب',
  'Resolved': 'تم الحل',
  'Under Investigation': 'قيد التحقيق',
  'Unresolved': 'غير محلول',
  'Completed': 'مكتمل',
  'Cancelled': 'ملغي',
  'Unable to Respond': 'تعذر الاستجابة',
  'Institutions per 100k Population': 'المؤسسات لكل 100 ألف نسمة',
  'Surgical Success Rate (%)': 'نسبة نجاح العمليات (%)',
  'Educational Pass Rate (%)': 'نسبة النجاح التعليمي (%)',
  'Police Resolution Rate (%)': 'نسبة الفصل في البلاغات (%)',
  'Avg Ambulance Response (min)': 'متوسط استجابة الإسعاف (دقيقة)'
};

const translations: Record<Language, Record<string, string>> = {
  en: {
    brandName: 'GovBalance',
    brandSubtitle: 'Equality & Services System',
    dashboard: 'Dashboard',
    governorates: 'Governorates',
    institutions: 'Institutions',
    services: 'Services',
    healthcare: 'Healthcare',
    education: 'Education',
    police: 'Security & Police',
    ambulance: 'Ambulance EMS',
    statistics: 'Statistical Records',
    comparisons: 'Equality Comparison',
    reports: 'Exports & Reports',
    users: 'Users Management',
    settings: 'System Settings',
    logout: 'Sign Out',
    toggleTheme: 'Toggle Theme',
    lightMode: 'Light Mode',
    darkMode: 'Dark Mode',
    toggleLanguage: 'Switch Language',

    // Login Page
    loginTitle: 'GovBalance Portal',
    loginSubtitle: 'Government Services & Equality Monitoring System',
    emailLabel: 'Official Email Address',
    emailPlaceholder: 'e.g. superadmin@govbalance.gov.eg',
    passwordLabel: 'Password',
    signIn: 'Sign In',
    authenticating: 'Authenticating...',
    loginError: 'Invalid credentials or connection issue.',
    demoSelector: 'Demo Credentials Selector',
    roleSuperAdmin: 'Super Admin',
    roleNationalAdmin: 'National Admin',
    roleCairoAdmin: 'Cairo Gov Admin',
    roleHospitalMgr: 'Hospital Manager',
    roleDataEntry: 'Data Entry Officer',
    roleAnalyst: 'Policy Analyst',

    // Dashboard
    dashboardSubtitle: 'Centralized national statistical monitor and equality analysis across all 27 Egyptian governorates.',
    dashboardErrorTitle: 'Error loading dashboard',
    dashboardErrorMsg: 'Failed to load national dashboard metrics',
    totalGov: 'Governorates Covered',
    totalInst: 'Registered Institutions',
    totalPop: 'Covered Population',
    surgRate: 'Surgical Success Rate',
    passRate: 'Educational Pass Rate',
    ambTime: 'Avg Response Time',
    minUnit: 'min',
    minShort: 'm',
    na: 'N/A',
    chartInstPer100k: 'Institutions per 100k Population by Governorate',
    chartInstPer100kSeries: 'Institutions / 100k',
    chartInstBySector: 'National Institution Distribution by Sector',
    govOverviewTableTitle: 'Governorate Equality Indicators & Service Outcomes',
    colPopulation: 'Population',
    colInstitutions: 'Institutions',
    colPer100k: 'Per 100k',
    colSurgSuccess: 'Surgical Success',
    colEduPass: 'Education Pass',
    colPoliceRes: 'Police Resolution',
    colAvgEms: 'Avg EMS Response',

    // Governorates Page
    govSubtitle: 'All 27 Egyptian administrative governorates, CAPMAS demographic census, and regional coverage.',
    searchGovPlaceholder: 'Search governorates...',
    areasDistricts: 'Areas / Districts',
    latestPop: 'Latest Population',
    notRecorded: 'Not Recorded',

    // Institutions Page
    instSubtitle: 'Registered public facilities, university hospitals, schools, police stations, and EMS centers.',
    searchInstPlaceholder: 'Search institutions or address...',
    colInstName: 'Institution Name',
    colTypeSector: 'Type & Sector',
    colLocation: 'Location',
    colEstablished: 'Established',
    colServices: 'Services',
    assignedSuffix: 'Assigned',

    // Comparisons Page
    compSubtitle: 'Cross-governorate equity analysis, per-capita distribution, and equality gap detection.',
    selectGovPrompt: 'Select Governorates to Compare:',
    runAnalysis: 'Run Comparative Analysis',
    analyzing: 'Analyzing...',
    gapsTitle: 'Identified Regional Equality Disparities',
    deficitLabel: 'deficit',
    indicatorLabel: 'Indicator',
    nationalAvgLabel: 'national avg',
    vsLabel: 'vs',
    compChartTitle: 'Healthcare & Education Facilities Density (Per 100k Population)',
    hospitalsPer100k: 'Hospitals / 100k',
    schoolsPer100k: 'Schools / 100k',
    compMatrixTitle: 'Detailed Comparative Matrix',
    basisLabel: 'Basis',
    colGovernorate: 'Governorate',
    colSurgSuccessPct: 'Surgery Success %',
    colPassRatePct: 'Pass Rate %',
    colPoliceResPct: 'Police Resolution %',
    colEmsResponse: 'EMS Response',
    colDataQuality: 'Data Quality',
    methodologyTitle: 'Academic Metric Methodology & Formal Formulas',

    // Reports Page
    reportsSubtitle: 'Generate and export official government reports in PDF, Microsoft Excel (.xlsx), or CSV formats.',
    step1Domain: '1. Select Report Domain & Data Scope',
    step2Format: '2. Choose File Export Format',
    repGov: 'Governorates Directory',
    repInst: 'Public Institutions Master',
    repHealth: 'Surgeries & Medical Log',
    repEdu: 'Academic Results & Scoring',
    repPolice: 'Security & Police Reports',
    repAmb: 'Ambulance & EMS Incidents',
    fmtPdf: 'PDF Document',
    fmtXlsx: 'Excel (.xlsx)',
    fmtCsv: 'CSV Table',
    compilingReport: 'Compiling Report...',
    downloadBtn: 'Download',
    reportSuccess: 'Report generated and downloaded successfully!',

    // Shared
    name: 'Name',
    area: 'Area',
    type: 'Type',
    date: 'Date',
    status: 'Status',
    score: 'Score',
    actions: 'Actions',
    loadingText: 'Loading...',
    noRecords: 'No records found.',

    // Services Page
    servicesSubtitle: 'Government service catalog, sector classification, and national institution assignments.',
    serviceName: 'Service Name',
    serviceCategory: 'Category',
    serviceDesc: 'Description',
    assignedInstitutions: 'Assigned Institutions',

    // Healthcare Page
    healthcareSubtitle: 'National surgical procedures, hospital capacity, and clinical outcome analytics.',
    totalSurgeries: 'Total Surgeries',
    successfulSurgeries: 'Successful',
    unsuccessfulSurgeries: 'Unsuccessful',
    followUpSurgeries: 'Under Follow-up',
    surgeryType: 'Surgery Type',
    hospitalName: 'Hospital',
    recentSurgeries: 'Recent Surgical Procedures',

    // Education Page
    educationSubtitle: 'Public & STEM secondary school performance, student results, and academic year comparisons.',
    registeredStudents: 'Registered Students',
    evaluatedResults: 'Evaluated Results',
    averageScore: 'Average Score',
    studentCode: 'Student Code',
    studentName: 'Student Name',
    schoolName: 'School',
    academicYear: 'Academic Year',
    recentResults: 'Student Exam Results',

    // Police Page
    policeSubtitle: 'Security directorates, citizen incident reports, and case resolution tracking.',
    totalReports: 'Total Reports',
    resolvedReports: 'Resolved',
    underInvestigation: 'Under Investigation',
    unresolvedReports: 'Unresolved',
    resolutionRate: 'Resolution Rate',
    reportCategory: 'Category',
    policeStation: 'Police Station',
    recentReports: 'Recent Police Reports',

    // Ambulance Page
    ambulanceSubtitle: 'Egyptian Ambulance Organization (123) dispatch logs and emergency response times.',
    totalIncidents: 'Total Incidents',
    completedIncidents: 'Completed',
    cancelledIncidents: 'Cancelled',
    unableToRespond: 'Unable to Respond',
    incidentType: 'Incident Type',
    ambulanceCenter: 'Ambulance Center',
    responseTime: 'Response Time',
    recentIncidents: 'Recent Ambulance Incidents',

    // Statistics Page
    statisticsSubtitle: 'Quarterly performance metrics, reporting periods, and cross-sector statistical records.',
    metricName: 'Performance Metric',
    reportingPeriod: 'Reporting Period',
    metricValue: 'Value',
    unitOfMeasure: 'Unit',

    // Users Page
    usersSubtitle: 'System user accounts, role-based access control (RBAC), and governorate/institution scoping.',
    fullName: 'Full Name',
    email: 'Email',
    role: 'Role',
    assignedScope: 'Assigned Scope',
    active: 'Active',
    inactive: 'Inactive',
    nationalScope: 'National (All)',

    // Settings Page
    settingsSubtitle: 'Configure national educational grading thresholds and system-wide evaluation policies.',
    defaultMaxScore: 'Default Maximum Score',
    defaultPassingThreshold: 'Default Passing Threshold',
    saveSettings: 'Save Configuration',
    saving: 'Saving...',
    settingsSaved: 'Grading configuration updated successfully!'
  },
  ar: {
    brandName: 'جوف بالانس',
    brandSubtitle: 'نظام رصد الخدمات والعدالة الإقليمية',
    dashboard: 'لوحة المؤشرات الوطنية',
    governorates: 'المحافظات',
    institutions: 'المؤسسات الحكومية',
    services: 'دليل الخدمات',
    healthcare: 'الرعاية الصحية والجراحة',
    education: 'التعليم والنتائج',
    police: 'الأمن والبلاغات الشرطية',
    ambulance: 'الإسعاف والطوارئ',
    statistics: 'السجلات الإحصائية',
    comparisons: 'مقارنة العدالة والمساواة',
    reports: 'التقارير والتصدير',
    users: 'إدارة المستخدمين والصلاحيات',
    settings: 'إعدادات النظام والتقييم',
    logout: 'تسجيل الخروج',
    toggleTheme: 'تبديل المظهر',
    lightMode: 'الوضع الفاتح',
    darkMode: 'الوضع الداكن',
    toggleLanguage: 'تغيير اللغة',

    // Login Page
    loginTitle: 'بوابة جوف بالانس',
    loginSubtitle: 'النظام الوطني لمتابعة الخدمات الحكومية والعدالة بين المحافظات',
    emailLabel: 'البريد الإلكتروني الرسمي',
    emailPlaceholder: 'مثال: superadmin@govbalance.gov.eg',
    passwordLabel: 'كلمة المرور',
    signIn: 'تسجيل الدخول',
    authenticating: 'جاري التحقق...',
    loginError: 'بيانات الدخول غير صحيحة أو تعذر الاتصال بالخادم.',
    demoSelector: 'حسابات التجربة السريعة',
    roleSuperAdmin: 'مدير النظام الأعلى',
    roleNationalAdmin: 'مدير قومي',
    roleCairoAdmin: 'مدير محافظة القاهرة',
    roleHospitalMgr: 'مدير مستشفى',
    roleDataEntry: 'مسؤول إدخال بيانات',
    roleAnalyst: 'محلل سياسات',

    // Dashboard
    dashboardSubtitle: 'منصة الرصد الإحصائي الوطني وتحليل العدالة وتوزيع الخدمات عبر محافظات مصر الـ 27.',
    dashboardErrorTitle: 'خطأ في تحميل لوحة المؤشرات',
    dashboardErrorMsg: 'تعذر تحميل البيانات الوطنية من الخادم',
    totalGov: 'المحافظات المشمولة',
    totalInst: 'المؤسسات المسجلة',
    totalPop: 'إجمالي السكان المشمولين',
    surgRate: 'نسبة نجاح العمليات',
    passRate: 'نسبة النجاح التعليمي',
    ambTime: 'متوسط استجابة الإسعاف',
    minUnit: 'دقيقة',
    minShort: 'د',
    na: 'غير متوفر',
    chartInstPer100k: 'المؤسسات لكل 100 ألف نسمة حسب المحافظة',
    chartInstPer100kSeries: 'مؤسسة / 100 ألف',
    chartInstBySector: 'توزيع المؤسسات الوطنية حسب القطاع',
    govOverviewTableTitle: 'مؤشرات العدالة ونتائج الخدمات على مستوى المحافظات',
    colPopulation: 'التعداد السكاني',
    colInstitutions: 'المؤسسات',
    colPer100k: 'لكل 100 ألف',
    colSurgSuccess: 'نجاح العمليات',
    colEduPass: 'النجاح التعليمي',
    colPoliceRes: 'حل البلاغات',
    colAvgEms: 'متوسط الإسعاف',

    // Governorates Page
    govSubtitle: 'جميع محافظات مصر الـ 27، التعداد السكاني للجهاز المركزي للتعبئة والإحصاء، والتغطية الإقليمية.',
    searchGovPlaceholder: 'ابحث عن محافظة...',
    areasDistricts: 'المناطق / المراكز',
    latestPop: 'أحدث تعداد سكاني',
    notRecorded: 'غير مسجل',

    // Institutions Page
    instSubtitle: 'المنشآت الحكومية المسجلة، المستشفيات الجامعية والعامة، المدارس، أقسام الشرطة، ومراكز الإسعاف.',
    searchInstPlaceholder: 'ابحث عن مؤسسة أو عنوان...',
    colInstName: 'اسم المؤسسة',
    colTypeSector: 'النوع والقطاع',
    colLocation: 'الموقع',
    colEstablished: 'تاريخ التأسيس',
    colServices: 'الخدمات',
    assignedSuffix: 'خدمة مُفعّلة',

    // Comparisons Page
    compSubtitle: 'تحليل العدالة بين المحافظات، التوزيع بالنسبة للسكان، واكتشاف فجوات الخدمة.',
    selectGovPrompt: 'اختر المحافظات للمقارنة:',
    runAnalysis: 'تشغيل التحليل المقارن',
    analyzing: 'جاري التحليل...',
    gapsTitle: 'فجوات العدالة الإقليمية المرصودة',
    deficitLabel: 'عجز',
    indicatorLabel: 'المؤشر',
    nationalAvgLabel: 'المتوسط الوطني',
    vsLabel: 'مقابل',
    compChartTitle: 'كثافة المنشآت الصحية والتعليمية (لكل 100 ألف نسمة)',
    hospitalsPer100k: 'مستشفى / 100 ألف',
    schoolsPer100k: 'مدرسة / 100 ألف',
    compMatrixTitle: 'مصفوفة المقارنة التفصيلية',
    basisLabel: 'أساس المقارنة',
    colGovernorate: 'المحافظة',
    colSurgSuccessPct: 'نجاح العمليات %',
    colPassRatePct: 'نسبة النجاح %',
    colPoliceResPct: 'حل البلاغات %',
    colEmsResponse: 'استجابة الإسعاف',
    colDataQuality: 'اكتمال البيانات',
    methodologyTitle: 'منهجية حساب المؤشرات والمعادلات المعتمدة',

    // Reports Page
    reportsSubtitle: 'إنشاء وتصدير التقارير الحكومية الرسمية بصيغ PDF و Excel (.xlsx) و CSV.',
    step1Domain: '1. اختر نطاق التقرير والقطاع',
    step2Format: '2. اختر صيغة ملف التصدير',
    repGov: 'دليل المحافظات والسكان',
    repInst: 'السجل الرئيسي للمؤسسات',
    repHealth: 'سجل العمليات والرعاية الصحية',
    repEdu: 'نتائج الطلاب والتقييم التعليمي',
    repPolice: 'التقارير والبلاغات الأمنية',
    repAmb: 'بلاغات وحوادث الإسعاف',
    fmtPdf: 'ملف PDF',
    fmtXlsx: 'ملف Excel (.xlsx)',
    fmtCsv: 'جدول CSV',
    compilingReport: 'جاري تجهيز التقرير...',
    downloadBtn: 'تحميل بصيغة',
    reportSuccess: 'تم إنشاء التقرير وتحميله بنجاح!',

    // Shared
    name: 'الاسم',
    area: 'المنطقة',
    type: 'النوع',
    date: 'التاريخ',
    status: 'الحالة',
    score: 'الدرجة',
    actions: 'الإجراءات',
    loadingText: 'جاري التحميل...',
    noRecords: 'لا توجد سجلات.',

    // Services Page
    servicesSubtitle: 'دليل الخدمات الحكومية، التصنيف القطاعي، وتوزيعها على المؤسسات الوطنية.',
    serviceName: 'اسم الخدمة',
    serviceCategory: 'القطاع',
    serviceDesc: 'الوصف',
    assignedInstitutions: 'المؤسسات المقدمة للخدمة',

    // Healthcare Page
    healthcareSubtitle: 'متابعة العمليات الجراحية الوطنية، كفاءة المستشفيات، وتحليل النتائج الطبية.',
    totalSurgeries: 'إجمالي العمليات',
    successfulSurgeries: 'عمليات ناجحة',
    unsuccessfulSurgeries: 'عمليات غير ناجحة',
    followUpSurgeries: 'تحت المتابعة',
    surgeryType: 'نوع الجراحة',
    hospitalName: 'المستشفى',
    recentSurgeries: 'أحدث العمليات الجراحية',

    // Education Page
    educationSubtitle: 'أداء المدارس الثانوية الحكومية وSTEM، نتائج الطلاب، ومقارنة الأعوام الدراسية.',
    registeredStudents: 'الطلاب المسجلون',
    evaluatedResults: 'النتائج المُقيّمة',
    averageScore: 'متوسط الدرجات',
    studentCode: 'كود الطالب',
    studentName: 'اسم الطالب',
    schoolName: 'المدرسة',
    academicYear: 'العام الدراسي',
    recentResults: 'نتائج امتحانات الطلاب',

    // Police Page
    policeSubtitle: 'مديريات الأمن، بلاغات المواطنين، ومتابعة معدلات الفصل في القضايا.',
    totalReports: 'إجمالي البلاغات',
    resolvedReports: 'تم حلها',
    underInvestigation: 'قيد التحقيق',
    unresolvedReports: 'غير محلولة',
    resolutionRate: 'نسبة الفصل',
    reportCategory: 'التصنيف',
    policeStation: 'قسم الشرطة',
    recentReports: 'أحدث البلاغات الشرطية',

    // Ambulance Page
    ambulanceSubtitle: 'سجلات هيئة الإسعاف المصرية (123) وزمن الاستجابة للطوارئ عبر المحافظات.',
    totalIncidents: 'إجمالي البلاغات',
    completedIncidents: 'استجابة مكتملة',
    cancelledIncidents: 'بلاغات ملغاة',
    unableToRespond: 'تعذر الاستجابة',
    incidentType: 'نوع الحادث',
    ambulanceCenter: 'مركز الإسعاف',
    responseTime: 'زمن الاستجابة',
    recentIncidents: 'أحدث حوادث الإسعاف',

    // Statistics Page
    statisticsSubtitle: 'مؤشرات الأداء الربع سنوية، فترات التقارير، والسجلات الإحصائية عبر القطاعات.',
    metricName: 'مؤشر الأداء',
    reportingPeriod: 'فترة التقرير',
    metricValue: 'القيمة',
    unitOfMeasure: 'وحدة القياس',

    // Users Page
    usersSubtitle: 'حسابات مستخدمي النظام، الصلاحيات، ونطاق المحافظات والمؤسسات المخصصة.',
    fullName: 'الاسم الكامل',
    email: 'البريد الإلكتروني',
    role: 'الدور الوظيفي',
    assignedScope: 'النطاق المخصص',
    active: 'نشط',
    inactive: 'غير نشط',
    nationalScope: 'وطني (الكل)',

    // Settings Page
    settingsSubtitle: 'إعداد الحدود القصوى للدرجات وعتبة النجاح المعتمدة في النظام التعليمي.',
    defaultMaxScore: 'الدرجة النهائية الافتراضية',
    defaultPassingThreshold: 'درجة النجاح الافتراضية',
    saveSettings: 'حفظ الإعدادات',
    saving: 'جاري الحفظ...',
    settingsSaved: 'تم تحديث إعدادات التقييم بنجاح!'
  }
};

const SettingsContext = createContext<SettingsContextType | undefined>(undefined);

export const SettingsProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [language, setLanguageState] = useState<Language>(() => (localStorage.getItem('govbalance_lang') as Language) || 'en');
  const [theme, setThemeState] = useState<Theme>(() => (localStorage.getItem('govbalance_theme') as Theme) || 'light');

  const setLanguage = (lang: Language) => {
    localStorage.setItem('govbalance_lang', lang);
    setLanguageState(lang);
  };

  const setTheme = (t: Theme) => {
    localStorage.setItem('govbalance_theme', t);
    setThemeState(t);
  };

  useEffect(() => {
    document.documentElement.dir = language === 'ar' ? 'rtl' : 'ltr';
    document.documentElement.lang = language;
  }, [language]);

  useEffect(() => {
    const root = document.documentElement;
    if (theme === 'dark') {
      root.classList.add('dark');
      root.style.colorScheme = 'dark';
    } else {
      root.classList.remove('dark');
      root.style.colorScheme = 'light';
    }
  }, [theme]);

  const t = (key: string) => translations[language][key] || key;

  const translateGov = (name: string) => {
    if (language !== 'ar') return name;
    return governorateTranslationsAr[name] || name;
  };

  const translateTerm = (term: string) => {
    if (language !== 'ar') return term;
    return termTranslationsAr[term] || term;
  };

  return (
    <SettingsContext.Provider value={{ language, theme, setLanguage, setTheme, t, translateGov, translateTerm, isRtl: language === 'ar' }}>
      {children}
    </SettingsContext.Provider>
  );
};

export const useSettings = () => {
  const context = useContext(SettingsContext);
  if (!context) throw new Error('useSettings must be used within SettingsProvider');
  return context;
};
