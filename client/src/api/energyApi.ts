import { api } from './client';
import type {
  EnergyRecord,
  EnergySummary,
  ModelMetrics,
  PagedResponse,
  PredictionHistory,
  PredictionRequest,
  PredictionResult
} from './types';

export const energyApi = {
  getRecords: (buildingId = 1, page = 1, pageSize = 100) =>
    api.get<PagedResponse<EnergyRecord>>('/api/energy-records', {
      params: { buildingId, page, pageSize }
    }).then(response => response.data),

  getSummary: (buildingId = 1) =>
    api.get<EnergySummary>('/api/energy-records/summary', {
      params: { buildingId }
    }).then(response => response.data),

  predict: (request: PredictionRequest) =>
    api.post<PredictionResult>('/api/prediction/predict', request)
      .then(response => response.data),

  getMetrics: () =>
    api.get<ModelMetrics>('/api/prediction/metrics')
      .then(response => response.data),

  getLatestPrediction: (buildingId = 1) =>
    api.get<PredictionHistory>('/api/prediction/latest', {
      params: { buildingId }
    }).then(response => response.data),

  getPredictionHistory: (buildingId = 1, page = 1, pageSize = 20) =>
    api.get<PagedResponse<PredictionHistory>>('/api/prediction/history', {
      params: { buildingId, page, pageSize }
    }).then(response => response.data),

  recordActual: (id: number, actualEnergyConsumptionKwh: number) =>
    api.put<PredictionHistory>(`/api/prediction/${id}/actual`, {
      actualEnergyConsumptionKwh
    }).then(response => response.data)
};
