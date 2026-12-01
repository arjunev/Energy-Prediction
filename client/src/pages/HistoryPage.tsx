import { useEffect, useState } from 'react';
import { Alert, Box, Button, Card, CardContent, CircularProgress, Dialog, DialogActions, DialogContent, DialogTitle, IconButton, Pagination, Table, TableBody, TableCell, TableContainer, TableHead, TableRow, TextField, Typography } from '@mui/material';
import EditOutlinedIcon from '@mui/icons-material/EditOutlined';
import { energyApi } from '../api/energyApi';
import { getApiError } from '../api/client';
import type { PredictionHistory } from '../api/types';
import { formatUtcDateTime } from '../utils/formatUtc';

export default function HistoryPage() {
  const [items, setItems] = useState<PredictionHistory[]>([]);
  const [page, setPage] = useState(1);
  const [pageCount, setPageCount] = useState(1);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editedItem, setEditedItem] = useState<PredictionHistory | null>(null);
  const [actualConsumption, setActualConsumption] = useState<number | null>(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    let mounted = true;
    setLoading(true);
    energyApi.getPredictionHistory(1, page, 20).then(result => {
      if (!mounted) return;
      setItems(result.items); setPageCount(result.totalPages || 1);
    }).catch(error => { if (mounted) setError(getApiError(error)); }).finally(() => { if (mounted) setLoading(false); });
    return () => { mounted = false; };
  }, [page]);

  const handleDialogOpen = (item: PredictionHistory) => {
    setEditedItem(item);
    setActualConsumption(item.actualEnergyConsumptionKwh);
    setDialogOpen(true);
  };

  const handleDialogClose = () => {
    setDialogOpen(false);
    setEditedItem(null);
    setActualConsumption(null);
  };

  const handleSave = async () => {
    if (!editedItem || actualConsumption === null || !Number.isFinite(actualConsumption) || actualConsumption < 0) {
      setError('Enter a valid actual consumption value greater than or equal to 0 kWh.');
      return;
    }

    setSaving(true);
    setError(null);
    try {
      const updated = await energyApi.recordActual(editedItem.id, actualConsumption);
      setItems(current => current.map(item => item.id === updated.id ? updated : item));
      handleDialogClose();
    } catch (saveError) {
      setError(getApiError(saveError));
    } finally {
      setSaving(false);
    }
  };

  return (
    <Card><CardContent>
      <Typography variant="h5" sx={{ mb: 0.5 }}>Prediction history</Typography><Typography color="text.secondary" sx={{ mb: 3 }}>Persisted forecast inputs and results</Typography>
      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      {loading ? <Box sx={{ display: 'grid', placeItems: 'center', py: 6 }}><CircularProgress /></Box> : (
        <TableContainer sx={{ overflowX: 'auto' }}><Table>
          <TableHead><TableRow><TableCell>Timestamp</TableCell><TableCell align="right">Temperature</TableCell><TableCell align="right">Occupancy</TableCell><TableCell align="right">Predicted kWh</TableCell><TableCell align="right">Actual kWh</TableCell><TableCell>Model</TableCell><TableCell align="center">Actions</TableCell></TableRow></TableHead>
          <TableBody>{items.map(item => <TableRow key={item.id} hover><TableCell>{formatUtcDateTime(item.predictionTimestamp)}</TableCell><TableCell align="right">{item.temperature.toFixed(1)} °C</TableCell><TableCell align="right">{item.occupancy}</TableCell><TableCell align="right"><strong>{item.predictedEnergyConsumptionKwh.toFixed(3)}</strong></TableCell><TableCell align="right">{item.actualEnergyConsumptionKwh?.toFixed(3) ?? 'Pending'}</TableCell><TableCell>{item.modelName}</TableCell>
            <TableCell align="center">
              <IconButton size="small" onClick={() => handleDialogOpen(item)}><EditOutlinedIcon fontSize="inherit" /></IconButton>
            </TableCell>
          </TableRow>)}</TableBody>
        </Table></TableContainer>
      )}
      <Box sx={{ display: 'flex', justifyContent: 'center', mt: 3 }}><Pagination count={pageCount} page={page} onChange={(_, value) => setPage(value)} color="primary" /></Box>

      <Dialog open={dialogOpen} onClose={handleDialogClose}>
        <DialogTitle>Edit Actual Consumption</DialogTitle>
        <DialogContent>
          <TextField
            autoFocus
            margin="dense"
            label="Actual Consumption (kWh)"
            type="number"
            fullWidth
            variant="outlined"
            value={actualConsumption ?? ''}
            onChange={e => setActualConsumption(e.target.value ? parseFloat(e.target.value) : null)}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={handleDialogClose} disabled={saving}>Cancel</Button>
          <Button onClick={handleSave} color="primary" disabled={saving}>
            {saving ? 'Saving...' : 'Save'}
          </Button>
        </DialogActions>
      </Dialog>
    </CardContent></Card>
  );
}
