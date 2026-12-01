import { useState } from 'react';
import { Alert, Box, Button, Card, CardContent, CircularProgress, Grid, TextField, Typography } from '@mui/material';
import BoltIcon from '@mui/icons-material/Bolt';
import { energyApi } from '../api/energyApi';
import { getApiError } from '../api/client';
import type { PredictionRequest, PredictionResult } from '../api/types';
import { formatUtcDateTime } from '../utils/formatUtc';

const nextHour = new Date(Date.now() + 2 * 60 * 60 * 1000);
nextHour.setUTCMinutes(0, 0, 0);

export default function PredictionPage() {
  const [form, setForm] = useState({ temperature: '24', humidity: '50', occupancy: '75', timestamp: nextHour.toISOString().slice(0, 16) });
  const [result, setResult] = useState<PredictionResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const update = (name: keyof typeof form) => (event: React.ChangeEvent<HTMLInputElement>) => setForm(current => ({ ...current, [name]: event.target.value }));
  const submit = async () => {
    setError(null); setLoading(true);
    try {
      const timestamp = `${form.timestamp}:00Z`;
      const request: PredictionRequest = { buildingId: 1, predictionTimestamp: timestamp, temperature: Number(form.temperature), humidity: Number(form.humidity), occupancy: Number(form.occupancy) };
      setResult(await energyApi.predict(request));
    } catch (error) { setError(getApiError(error)); } finally { setLoading(false); }
  };

  return (
    <Grid container spacing={3}>
      <Grid size={{ xs: 12, md: 7 }}><Card><CardContent>
        <Typography variant="h5" sx={{ mb: 0.5 }}>Next-hour prediction</Typography><Typography color="text.secondary" sx={{ mb: 3 }}>Enter current building conditions.</Typography>
        {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
        <Grid container spacing={2}>
          <Grid size={{ xs: 12, sm: 6 }}><TextField fullWidth type="datetime-local" label="Prediction date and hour (UTC)" value={form.timestamp} onChange={update('timestamp')} slotProps={{ inputLabel: { shrink: true } }} /></Grid>
          <Grid size={{ xs: 12, sm: 6 }}><TextField fullWidth type="number" label="Temperature (°C)" value={form.temperature} onChange={update('temperature')} inputProps={{ min: -80, max: 80 }} /></Grid>
          <Grid size={{ xs: 12, sm: 6 }}><TextField fullWidth type="number" label="Humidity (%)" value={form.humidity} onChange={update('humidity')} inputProps={{ min: 0, max: 100 }} /></Grid>
          <Grid size={{ xs: 12, sm: 6 }}><TextField fullWidth type="number" label="Occupancy" value={form.occupancy} onChange={update('occupancy')} inputProps={{ min: 0 }} /></Grid>
          <Grid size={12}><Button variant="contained" size="large" onClick={submit} disabled={loading} startIcon={loading ? <CircularProgress size={18} color="inherit" /> : <BoltIcon />}>Predict consumption</Button></Grid>
        </Grid>
      </CardContent></Card></Grid>
      <Grid size={{ xs: 12, md: 5 }}><Card sx={{ height: '100%', minHeight: 280, bgcolor: '#0f172a', color: '#fff' }}><CardContent sx={{ height: '100%', display: 'flex', flexDirection: 'column', justifyContent: 'center', alignItems: 'center', textAlign: 'center' }}>
        <Typography variant="subtitle1" sx={{ color: '#94a3b8' }}>Predicted electricity consumption</Typography>
        {result ? <><Typography variant="h3" sx={{ my: 2, color: '#38bdf8' }}>{result.predictedEnergyConsumptionKwh.toFixed(3)} kWh</Typography><Typography color="#cbd5e1">{formatUtcDateTime(result.predictionTimestamp)}</Typography><Typography variant="caption" sx={{ mt: 2, color: '#94a3b8' }}>{result.modelName}</Typography></> : <Typography sx={{ mt: 2, color: '#94a3b8' }}>Submit the form to generate a forecast.</Typography>}
      </CardContent></Card></Grid>
    </Grid>
  );
}
