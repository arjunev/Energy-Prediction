import { useState } from 'react';
import { Alert, Box, Button, Card, CardContent, CircularProgress, IconButton, InputAdornment, TextField, Typography } from '@mui/material';
import BoltIcon from '@mui/icons-material/Bolt';
import VisibilityOutlinedIcon from '@mui/icons-material/VisibilityOutlined';
import VisibilityOffOutlinedIcon from '@mui/icons-material/VisibilityOffOutlined';
import { Navigate, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { getApiError } from '../api/client';

export default function LoginPage() {
  const { user, login } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [emailError, setEmailError] = useState<string | null>(null);
  const [passwordError, setPasswordError] = useState<string | null>(null);

  if (user) return <Navigate to="/" replace />;

  const submit = async () => {
    setError(null);
    setEmailError(null);
    setPasswordError(null);

    const normalizedEmail = email.trim();
    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!normalizedEmail) {
      setEmailError('Email is required.');
      return;
    }
    if (!emailPattern.test(normalizedEmail)) {
      setEmailError('Enter a valid email address.');
      return;
    }
    if (!password) {
      setPasswordError('Password is required.');
      return;
    }

    setLoading(true);
    try {
      await login(email, password);
      navigate('/');
    } catch (loginError) {
      setError(getApiError(loginError));
    } finally {
      setLoading(false);
    }
  };

  return (
    <Box sx={{ minHeight: '100vh', display: 'grid', placeItems: 'center', bgcolor: '#f1f5f9', p: 2 }}>
      <Card sx={{ width: '100%', maxWidth: 420 }}><CardContent sx={{ p: 4 }}>
        <Box sx={{ display: 'flex', alignItems: 'center', mb: 3, color: '#1d4ed8' }}>
          <BoltIcon sx={{ mr: 1 }} /><Typography variant="h5" color="text.primary">Energy Intelligence</Typography>
        </Box>
        <Typography variant="h6" sx={{ mb: 3 }}>Sign in</Typography>
        {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
        <TextField
          fullWidth
          label="Email"
          type="email"
          value={email}
          onChange={event => {
            setEmail(event.target.value);
            if (emailError) setEmailError(null);
          }}
          onBlur={() => {
            setEmailError(null);
            if (!email) setEmailError('Email is required');
            else if (!/\S+@\S+\.\S+/.test(email)) setEmailError('Email is invalid');
          }}
          sx={{ mb: 2 }}
          error={!!emailError}
          helperText={emailError}
        />
        <TextField
          fullWidth
          label="Password"
          type={showPassword ? 'text' : 'password'}
          value={password}
          onChange={event => {
            setPassword(event.target.value);
            if (passwordError) setPasswordError(null);
          }}
          onKeyDown={event => { if (event.key === 'Enter') submit(); }}
          sx={{ mb: 3 }}
          error={!!passwordError}
          helperText={passwordError}
          InputProps={{
            endAdornment: (
              <InputAdornment position="end">
                <IconButton
                  onClick={() => setShowPassword(prev => !prev)}
                  edge="end"
                  size="small"
                >
                  {showPassword ? <VisibilityOutlinedIcon /> : <VisibilityOffOutlinedIcon />}
                </IconButton>
              </InputAdornment>
            ),
          }}
        />
        <Button fullWidth size="large" variant="contained" onClick={submit} disabled={loading}>
          {loading ? <CircularProgress size={22} color="inherit" /> : 'Sign in'}
        </Button>
      </CardContent></Card>
    </Box>
  );
}
