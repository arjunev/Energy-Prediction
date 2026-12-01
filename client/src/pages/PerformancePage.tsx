import { useEffect, useState } from 'react';
import { Alert, Box, Card, CardContent, CircularProgress, Grid, Typography } from '@mui/material';
import { CartesianGrid, Legend, Line, LineChart, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { energyApi } from '../api/energyApi';
import { getApiError } from '../api/client';
import type { ModelMetrics, PredictionHistory } from '../api/types';
import { formatUtcTime } from '../utils/formatUtc';

export default function PerformancePage() {
  const [metrics, setMetrics] = useState<ModelMetrics | null>(null);
  const [history, setHistory] = useState<PredictionHistory[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let mounted = true;
    Promise.all([energyApi.getMetrics(), energyApi.getPredictionHistory(1, 1, 50)])
      .then(([nextMetrics, nextHistory]) => { if (mounted) { setMetrics(nextMetrics); setHistory(nextHistory.items.filter(item => item.actualEnergyConsumptionKwh !== null).reverse()); } })
      .catch(error => { if (mounted) setError(getApiError(error)); })
      .finally(() => { if (mounted) setLoading(false); });
    return () => { mounted = false; };
  }, []);

  if (loading) return <Box sx={{ display: 'grid', placeItems: 'center', minHeight: 300 }}><CircularProgress /></Box>;
  const chartData = history.map(item => ({ time: formatUtcTime(item.predictionTimestamp), actual: item.actualEnergyConsumptionKwh, predicted: item.predictedEnergyConsumptionKwh }));

  return (
    <Box>
      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      <Typography variant="h4" sx={{ mb: 3 }}>Model performance</Typography>
      <Grid container spacing={2.5}>
        <Grid size={{ xs: 12, md: 4 }}><Card><CardContent><Typography color="text.secondary">MAE</Typography><Typography variant="h4" sx={{ mt: 1 }}>{metrics?.meanAbsoluteError.toFixed(3) ?? '—'} kWh</Typography><Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>Average absolute forecast error.</Typography></CardContent></Card></Grid>
        <Grid size={{ xs: 12, md: 4 }}><Card><CardContent><Typography color="text.secondary">RMSE</Typography><Typography variant="h4" sx={{ mt: 1 }}>{metrics?.rootMeanSquaredError.toFixed(3) ?? '—'} kWh</Typography><Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>Typical error, with larger errors weighted more.</Typography></CardContent></Card></Grid>
        <Grid size={{ xs: 12, md: 4 }}><Card><CardContent><Typography color="text.secondary">R-squared</Typography><Typography variant="h4" sx={{ mt: 1 }}>{metrics?.rSquared.toFixed(4) ?? '—'}</Typography><Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>Proportion of variation explained by the model.</Typography></CardContent></Card></Grid>
        <Grid size={12}><Card sx={{ height: 420, minWidth: 0 }}><CardContent sx={{ height: '100%', minWidth: 0 }}><Typography variant="h6" sx={{ mb: 2 }}>Actual vs predicted consumption</Typography>{chartData.length ? (
          <ResponsiveContainer width="100%" height={330}><LineChart data={chartData}><CartesianGrid strokeDasharray="3 3" vertical={false}/><XAxis dataKey="time"/><YAxis/><Tooltip/><Legend/><Line type="monotone" dataKey="actual" stroke="#059669" strokeWidth={2} dot={false}/><Line type="monotone" dataKey="predicted" stroke="#1d4ed8" strokeWidth={2} dot={false}/></LineChart></ResponsiveContainer>
        ) : <Alert severity="info">No actual readings have been linked to prediction records yet.</Alert>}</CardContent></Card></Grid>
      </Grid>
    </Box>
  );
}
