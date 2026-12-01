import { createTheme } from '@mui/material/styles';

export const theme = createTheme({
  palette: {
    mode: 'light',
    primary: { main: '#1d4ed8', dark: '#1e3a8a', light: '#60a5fa' },
    secondary: { main: '#0891b2' },
    success: { main: '#059669' },
    warning: { main: '#d97706' },
    error: { main: '#dc2626' },
    background: { default: '#f4f7fb', paper: '#ffffff' },
    text: { primary: '#172033', secondary: '#64748b' }
  },
  shape: { borderRadius: 12 },
  typography: {
    fontFamily: 'Inter, Segoe UI, Arial, sans-serif',
    h4: { fontWeight: 750, letterSpacing: '-0.02em' },
    h5: { fontWeight: 700, letterSpacing: '-0.01em' },
    h6: { fontWeight: 700 },
    subtitle1: { fontWeight: 600 },
    button: { textTransform: 'none', fontWeight: 700 }
  },
  components: {
    MuiCard: {
      styleOverrides: { root: { border: '1px solid #e5edf6', boxShadow: '0 8px 24px rgba(15,23,42,0.04)' } }
    },
    MuiDrawer: {
      styleOverrides: { paper: { borderRight: '1px solid #e5edf6' } }
    }
  }
});
