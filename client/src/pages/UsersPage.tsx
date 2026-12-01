import { useState } from 'react';
import { Alert, Box, Button, Card, CardContent, CircularProgress, IconButton, InputAdornment, MenuItem, TextField, Typography } from '@mui/material';
import PersonAddOutlinedIcon from '@mui/icons-material/PersonAddOutlined';
import VisibilityOutlinedIcon from '@mui/icons-material/VisibilityOutlined';
import VisibilityOffOutlinedIcon from '@mui/icons-material/VisibilityOffOutlined';
import { api, getApiError } from '../api/client';

export default function UsersPage() {
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [role, setRole] = useState('User');
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [fieldErrors, setFieldErrors] = useState<{ fullName?: string; email?: string; password?: string }>({});

  const submit = async () => {
    setError(null);
    setMessage(null);

    const errors: { fullName?: string; email?: string; password?: string } = {};
    if (fullName.trim().length < 2) errors.fullName = 'Full name must contain at least 2 characters.';
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim())) errors.email = 'Enter a valid email address.';
    if (password.length < 8) errors.password = 'Password must contain at least 8 characters.';
    setFieldErrors(errors);

    if (Object.keys(errors).length > 0) return;

    setLoading(true);
    try {
      await api.post('/api/auth/register', { fullName, email, password, role });
      setMessage('User registered successfully.');
      setFullName(''); setEmail(''); setPassword(''); setRole('User');
    } catch (registrationError) {
      setError(getApiError(registrationError));
    } finally {
      setLoading(false);
    }
  };

  return (
    <Box sx={{ maxWidth: 700 }}>
      <Card><CardContent>
        <Box sx={{ display: 'flex', alignItems: 'center', mb: 1 }}><PersonAddOutlinedIcon sx={{ mr: 1, color: 'primary.main' }} /><Typography variant="h5">Register user</Typography></Box>
        <Typography color="text.secondary" sx={{ mb: 3 }}>Create an account for another application user.</Typography>
        {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
        {message && <Alert severity="success" sx={{ mb: 2 }}>{message}</Alert>}
        <Box sx={{ display: 'grid', gridTemplateColumns: { xs: '1fr', sm: '1fr 1fr' }, gap: 2 }}>
          <TextField
            label="Full name"
            value={fullName}
            onChange={event => {
              setFullName(event.target.value);
              if (fieldErrors.fullName) setFieldErrors(current => ({ ...current, fullName: undefined }));
            }}
            error={!!fieldErrors.fullName}
            helperText={fieldErrors.fullName}
          />
          <TextField
            label="Email"
            type="email"
            value={email}
            onChange={event => {
              setEmail(event.target.value);
              if (fieldErrors.email) setFieldErrors(current => ({ ...current, email: undefined }));
            }}
            error={!!fieldErrors.email}
            helperText={fieldErrors.email}
          />
          <TextField
            label="Password"
            type={showPassword ? 'text' : 'password'}
            value={password}
            onChange={event => {
              setPassword(event.target.value);
              if (fieldErrors.password) setFieldErrors(current => ({ ...current, password: undefined }));
            }}
            error={!!fieldErrors.password}
            helperText={fieldErrors.password ? fieldErrors.password : 'Minimum 8 characters'}
            InputProps={{
              endAdornment: (
                <InputAdornment position="end">
                  <IconButton
                    onClick={() => setShowPassword(!showPassword)}
                    edge="end"
                  >
                    {showPassword ?<VisibilityOutlinedIcon />: <VisibilityOffOutlinedIcon />}
                  </IconButton>
                </InputAdornment>
              ),
            }}
          />
          <TextField select label="Role" value={role} onChange={event => setRole(event.target.value)}>
            <MenuItem value="User">User</MenuItem><MenuItem value="Admin">Admin</MenuItem>
          </TextField>
        </Box>
        <Button variant="contained" sx={{ mt: 3 }} onClick={submit} disabled={loading}>
          {loading ? <CircularProgress size={20} color="inherit" /> : 'Register user'}
        </Button>
      </CardContent></Card>
    </Box>
  );
}
