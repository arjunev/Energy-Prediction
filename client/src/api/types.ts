export interface PagedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface EnergyRecord {
  id: number;
  timestamp: string;
  buildingId: number;
  temperature: number;
  humidity: number;
  occupancy: number;
  hourOfDay: number;
  dayOfWeek: number;
  isWeekend: boolean;
  energyConsumptionKwh: number;
}

export interface EnergySummary {
  buildingId: number | null;
  fromUtc: string | null;
  toUtc: string | null;
  recordCount: number;
  totalConsumptionKwh: number;
  averageDailyConsumptionKwh: number;
  latestReadingUtc: string | null;
}

export interface ModelMetrics {
  id: number;
  modelName: string;
  trainedAtUtc: string;
  trainingStartUtc: string;
  trainingEndUtc: string;
  testStartUtc: string;
  testEndUtc: string;
  trainingRowCount: number;
  testRowCount: number;
  meanAbsoluteError: number;
  rootMeanSquaredError: number;
  rSquared: number;
  baselineMeanAbsoluteError: number | null;
  baselineRootMeanSquaredError: number | null;
}

export interface PredictionRequest {
  buildingId: number;
  predictionTimestamp: string;
  temperature: number;
  humidity: number;
  occupancy: number;
}

export interface PredictionResult {
  predictedEnergyConsumptionKwh: number;
  predictionTimestamp: string;
  inputParameters: {
    buildingId: number;
    predictionTimestamp: string;
    temperature: number;
    humidity: number;
    occupancy: number;
  };
  modelName: string;
}

export interface PredictionHistory {
  id: number;
  buildingId: number;
  predictionTimestamp: string;
  temperature: number;
  humidity: number;
  occupancy: number;
  hourOfDay: number;
  dayOfWeek: number;
  isWeekend: boolean;
  predictedEnergyConsumptionKwh: number;
  actualEnergyConsumptionKwh: number | null;
  modelName: string;
  createdAtUtc: string;
}
