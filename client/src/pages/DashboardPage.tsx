import { useEffect, useMemo, useState } from 'react';
import { Alert, Box, Card, CardContent, Chip, CircularProgress, Grid, Typography } from '@mui/material';
import BoltOutlinedIcon from '@mui/icons-material/BoltOutlined';
import PeopleOutlineIcon from '@mui/icons-material/PeopleOutline';
import ThermostatOutlinedIcon from '@mui/icons-material/ThermostatOutlined';
import OpacityOutlinedIcon from '@mui/icons-material/OpacityOutlined';
import { Area, AreaChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { energyApi } from '../api/energyApi';
import { getApiError } from '../api/client';
import type { EnergyRecord, EnergySummary, ModelMetrics, PredictionHistory } from '../api/types';
import { formatUtcDateTime } from '../utils/formatUtc';

export default function DashboardPage() {
  const [summary, setSummary] = useState<EnergySummary | null>(null);
  const [records, setRecords] = useState<EnergyRecord[]>([]);
  const [metrics, setMetrics] = useState<ModelMetrics | null>(null);
  const [latest, setLatest] = useState<PredictionHistory | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let mounted = true;
    Promise.all([energyApi.getSummary(1), energyApi.getRecords(1, 1, 168), energyApi.getMetrics(), energyApi.getLatestPrediction(1).catch(() => null)])
      .then(([nextSummary, page, nextMetrics, nextLatest]) => {
        if (!mounted) return;
        setSummary(nextSummary); setRecords(page.items); setMetrics(nextMetrics); setLatest(nextLatest);
      })
      .catch(error => { if (mounted) setError(getApiError(error)); })
      .finally(() => { if (mounted) setLoading(false); });
    return () => { mounted = false; };
  }, []);

  const chartData = useMemo(() => [...records].reverse().map(record => ({
    time: formatUtcDateTime(record.timestamp).replace(' UTC', ''),
    consumption: record.energyConsumptionKwh
  })), [records]);
  const latestRecord = records[0];
  const cards = [
    { title: 'Total Consumption', value: summary ? `${summary.totalConsumptionKwh.toFixed(1)} kWh` : '—', detail: `${summary?.recordCount ?? 0} hourly readings`, icon: <BoltOutlinedIcon />, color: '#1d4ed8' },
    { title: 'Daily Average', value: summary ? `${summary.averageDailyConsumptionKwh.toFixed(1)} kWh` : '—', detail: 'Per recorded day', icon: <BoltOutlinedIcon />, color: '#0891b2' },
    { title: 'Next-Hour Forecast', value: latest ? `${latest.predictedEnergyConsumptionKwh.toFixed(1)} kWh` : '—', detail: latest ? formatUtcDateTime(latest.predictionTimestamp) : 'No prediction yet', icon: <BoltOutlinedIcon />, color: '#059669' },
    { title: 'Occupancy', value: latestRecord ? latestRecord.occupancy.toString() : '—', detail: 'Latest reading', icon: <PeopleOutlineIcon />, color: '#7c3aed' },
    { title: 'Temperature', value: latestRecord ? `${latestRecord.temperature.toFixed(1)} °C` : '—', detail: 'Latest reading', icon: <ThermostatOutlinedIcon />, color: '#d97706' },
    { title: 'Humidity', value: latestRecord ? `${latestRecord.humidity.toFixed(1)} %` : '—', detail: 'Relative humidity', icon: <OpacityOutlinedIcon />, color: '#0284c7' }
  ];

  if (loading) return <Box sx={{ display: 'grid', placeItems: 'center', minHeight: 300 }}><CircularProgress /></Box>;
  return (
    <Box>
      <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', mb: 3, gap: 2, flexWrap: 'wrap' }}>
        <Box><Typography variant="h4" sx={{ mb: 0.5 }}>Energy overview</Typography><Typography color="text.secondary">Monitor consumption and forecasting performance</Typography></Box>
        <Chip label="Synthetic dataset" color="primary" variant="outlined" />
      </Box>
      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      <Grid container spacing={2.5}>{cards.map(card => (
        <Grid key={card.title} size={{ xs: 12, sm: 6, lg: 4 }}><Card sx={{ height: '100%' }}><CardContent sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
          <Box sx={{ width: 48, height: 48, borderRadius: 3, display: 'grid', placeItems: 'center', bgcolor: `${card.color}12`, color: card.color }}>{card.icon}</Box>
          <Box><Typography variant="body2" color="text.secondary">{card.title}</Typography><Typography variant="h5" sx={{ my: 0.25 }}>{card.value}</Typography><Typography variant="caption" color="text.secondary">{card.detail}</Typography></Box>
        </CardContent></Card></Grid>
      ))}</Grid>
      <Grid container spacing={2.5} sx={{ mt: 0.5 }}>
        <Grid size={{ xs: 12, lg: 8 }}><Card sx={{ height: 360, minWidth: 0 }}><CardContent sx={{ height: '100%', minWidth: 0 }}>
          <Typography variant="h6" sx={{ mb: 2 }}>Historical consumption</Typography>
          <ResponsiveContainer width="100%" height={280}>
            <AreaChart data={chartData}>
              <defs>
                <linearGradient id="energyFill" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="5%" stopColor="#1d4ed8" stopOpacity={0.35}/>
                  <stop offset="95%" stopColor="#1d4ed8" stopOpacity={0.03}/>
                </linearGradient>
              </defs>
              <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#e2e8f0"/>
              <XAxis dataKey="time" hide/>
              <YAxis tickFormatter={value => `${value} kWh`} width={68}/>
              <Tooltip/>
              <Area type="monotone" dataKey="consumption" stroke="#1d4ed8" strokeWidth={2} fill="url(#energyFill)"/>
            </AreaChart>
          </ResponsiveContainer>
        </CardContent></Card></Grid>
        <Grid size={{ xs: 12, lg: 4 }}><Card sx={{ height: 360 }}><CardContent><Typography variant="h6" sx={{ mb: 2 }}>Model metrics</Typography>{metrics ? (
          <Box sx={{ display: 'grid', gap: 1.5 }}><Metric label="MAE" value={`${metrics.meanAbsoluteError.toFixed(3)} kWh`}/><Metric label="RMSE" value={`${metrics.rootMeanSquaredError.toFixed(3)} kWh`}/><Metric label="R-squared" value={metrics.rSquared.toFixed(4)}/><Metric label="Baseline MAE" value={metrics.baselineMeanAbsoluteError?.toFixed(3) ?? '—'}/></Box>
        ) : <Typography color="text.secondary">No trained metrics are available.</Typography>}</CardContent></Card></Grid>
      </Grid>
    </Box>
  );
}

function Metric({ label, value }: { label: string; value: string }) {
  return <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', px: 1.5, py: 1.25, bgcolor: '#f8fafc', borderRadius: 2 }}><Typography variant="body2" color="text.secondary">{label}</Typography><Typography variant="subtitle1">{value}</Typography></Box>;
}
