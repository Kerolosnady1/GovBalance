export interface User {
  id: number;
  email: string;
  fullName: string;
  role: string;
  assignedGovernorateId?: number;
  assignedGovernorateName?: string;
  assignedInstitutionId?: number;
  assignedInstitutionName?: string;
  isActive: boolean;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAtUtc: string;
  user: User;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface Governorate {
  governorateId: number;
  governorateName: string;
  areaCount: number;
  institutionCount: number;
  latestPopulationYear?: number;
  latestPopulationCount?: number;
}

export interface Area {
  areaId: number;
  areaName: string;
  governorateId: number;
  governorateName: string;
  institutionCount: number;
}

export interface Institution {
  institutionId: number;
  institutionName: string;
  address: string;
  establishmentDate: string;
  areaId: number;
  areaName: string;
  governorateId: number;
  governorateName: string;
  institutionTypeId: number;
  institutionTypeName: string;
  sector: string;
  serviceCount: number;
}

export interface NationalDashboard {
  totalGovernorates: number;
  totalAreas: number;
  totalInstitutions: number;
  totalHospitals: number;
  totalSchools: number;
  totalPoliceStations: number;
  totalAmbulanceCenters: number;
  totalOtherInstitutions: number;
  totalServiceTypes: number;
  totalInstitutionServiceAssignments: number;
  totalCoveredPopulation: number;
  populationReferenceYear?: number;
  nationalInstitutionsPer100k?: number;
  totalSurgeries: number;
  classifiedSurgeries: number;
  nationalSurgicalSuccessRate?: number;
  nationalSurgicalFailureRate?: number;
  totalStudentResults: number;
  nationalEducationPassRate?: number;
  nationalEducationFailureRate?: number;
  totalPoliceReports: number;
  nationalPoliceResolutionRate?: number;
  totalAmbulanceIncidents: number;
  nationalAvgAmbulanceResponseMinutes?: number;
  institutionDistribution: { sector: string; count: number }[];
  serviceAvailability: {
    serviceCategory: string;
    distinctServices: number;
    institutionAssignments: number;
    governoratesCovered: number;
    totalGovernorates: number;
    coveragePercentage: number;
  }[];
  governorateSummaries: {
    governorateId: number;
    governorateName: string;
    populationYear?: number;
    populationCount?: number;
    totalInstitutions: number;
    hospitalsCount: number;
    schoolsCount: number;
    policeStationsCount: number;
    ambulanceCentersCount: number;
    totalAssignedServices: number;
    institutionsPer100k?: number;
    hospitalsPer100k?: number;
    schoolsPer100k?: number;
    surgicalSuccessRate?: number;
    educationPassRate?: number;
    policeResolutionRate?: number;
    avgAmbulanceResponseMinutes?: number;
  }[];
}

export interface Surgery {
  surgeryId: number;
  surgeryDate: string;
  institutionId: number;
  institutionName: string;
  governorateId: number;
  governorateName: string;
  surgeryTypeId: number;
  surgeryTypeName: string;
  outcomeId: number;
  outcomeName: string;
  isClassifiedOutcome: boolean;
}

export interface StudentResult {
  studentResultId: number;
  studentId: number;
  studentCode: string;
  studentName: string;
  institutionName: string;
  governorateName: string;
  academicYearId: number;
  yearName: string;
  totalScore: number;
  applicableMaxScore: number;
  applicablePassingThreshold: number;
  resultStatus: string;
}

export interface PoliceReport {
  policeReportId: number;
  reportDate: string;
  reportCategory: string;
  reportStatus: string;
  institutionName: string;
  governorateName: string;
}

export interface AmbulanceIncident {
  incidentId: number;
  incidentDate: string;
  incidentType: string;
  responseTimeMinutes?: number;
  incidentStatus: string;
  ambulanceCenterName: string;
  governorateName: string;
}

export interface GovernorateComparisonReport {
  timePeriodLabel: string;
  populationYear?: number;
  comparisonBasis: string;
  metricDefinitions: {
    metricKey: string;
    metricName: string;
    formulaOrDefinition: string;
    comparisonBasis: string;
    caveat: string;
  }[];
  governorates: {
    governorateId: number;
    governorateName: string;
    populationCount?: number;
    hasPopulationData: boolean;
    hospitalsCount: number;
    schoolsCount: number;
    policeStationsCount: number;
    ambulanceCentersCount: number;
    totalInstitutions: number;
    hospitalsPer100k?: number;
    schoolsPer100k?: number;
    surgicalSuccessRate?: number;
    educationPassRate?: number;
    policeResolutionRate?: number;
    averageAmbulanceResponseMinutes?: number;
    dataCompletenessPercentage: number;
  }[];
  identifiedGaps: {
    governorateId: number;
    governorateName: string;
    domain: string;
    indicator: string;
    governorateValue: number;
    nationalAverage: number;
    gapPercentage: number;
    severity: string;
  }[];
}
