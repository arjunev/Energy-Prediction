import { useState } from 'react';
import {
  AppBar,
  Box,
  CssBaseline,
  Divider,
  Drawer,
  IconButton,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Toolbar,
  Typography,
  useMediaQuery
} from '@mui/material';
import MenuIcon from '@mui/icons-material/Menu';
import DashboardIcon from '@mui/icons-material/Dashboard';
import BoltIcon from '@mui/icons-material/Bolt';
import HistoryIcon from '@mui/icons-material/History';
import AnalyticsIcon from '@mui/icons-material/Analytics';
import PeopleIcon from '@mui/icons-material/People';
import LogoutIcon from '@mui/icons-material/Logout';
import { NavLink, Outlet, useLocation } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

const drawerWidth = 248;

const navigation = [
  { label: 'Dashboard', to: '/', icon: <DashboardIcon /> },
  { label: 'Prediction', to: '/prediction', icon: <BoltIcon /> },
  { label: 'Prediction History', to: '/history', icon: <HistoryIcon /> },
  { label: 'Model Performance', to: '/performance', icon: <AnalyticsIcon /> },
  { label: 'Register User', to: '/users', icon: <PeopleIcon /> }
];

export default function AppShell() {
  const [mobileOpen, setMobileOpen] = useState(false);
  const { user, logout } = useAuth();
  const isDesktop = useMediaQuery('(min-width:900px)');
  const location = useLocation();
  const current = navigation.find(item => item.to === location.pathname)?.label ?? 'Energy Intelligence';

  const drawer = (
    <Box sx={{ height: '100%', bgcolor: '#0f172a', color: '#fff' }}>
      <Toolbar sx={{ px: 3 }}>
        <BoltIcon sx={{ color: '#38bdf8', mr: 1 }} />
        <Typography variant="h6" sx={{ letterSpacing: '-0.02em' }}>Energy Intel</Typography>
      </Toolbar>
      <Divider sx={{ borderColor: 'rgba(148,163,184,.18)' }} />
      <List sx={{ px: 1.5, py: 2 }}>
        {navigation.map(item => (
          <ListItemButton
            key={item.to}
            component={NavLink}
            to={item.to}
            onClick={() => setMobileOpen(false)}
            sx={{
              mb: 0.75,
              borderRadius: 2,
              color: '#cbd5e1',
              '& .MuiListItemIcon-root': { color: 'inherit', minWidth: 42 },
              '&.active': { bgcolor: '#1d4ed8', color: '#fff' },
              '&:hover': { bgcolor: 'rgba(29,78,216,.55)', color: '#fff' }
            }}
          >
            <ListItemIcon>{item.icon}</ListItemIcon>
            <ListItemText primary={item.label} />
          </ListItemButton>
        ))}
      </List>
      <Box sx={{ position: 'absolute', bottom: 24, left: 24, right: 24 }}>
        <Typography variant="body2" sx={{ fontWeight: 600 }}>{user?.fullName}</Typography>
        <Typography variant="caption" sx={{ color: '#94a3b8', display: 'block', mb: 1 }}>{user?.email}</Typography>
        <ListItemButton onClick={logout} sx={{ borderRadius: 2, px: 1 }}>
          <ListItemIcon sx={{ minWidth: 36, color: '#cbd5e1' }}><LogoutIcon fontSize="small" /></ListItemIcon>
          <ListItemText primary="Sign out" />
        </ListItemButton>
      </Box>
    </Box>
  );

  return (
    <Box sx={{ display: 'flex', minHeight: '100vh' }}>
      <CssBaseline />
      <AppBar
        position="fixed"
        elevation={0}
        sx={{
          width: isDesktop ? `calc(100% - ${drawerWidth}px)` : '100%',
          ml: isDesktop ? `${drawerWidth}px` : 0,
          bgcolor: 'rgba(255,255,255,.96)',
          color: 'text.primary',
          borderBottom: '1px solid #e5edf6',
          backdropFilter: 'blur(12px)' 
        }}
      >
        <Toolbar>
          {!isDesktop && (
            <IconButton edge="start" onClick={() => setMobileOpen(true)} sx={{ mr: 2 }}>
              <MenuIcon />
            </IconButton>
          )}
          <Typography variant="h6">{current}</Typography>
        </Toolbar>
      </AppBar>

      {isDesktop ? (
        <Drawer variant="permanent" open sx={{ width: drawerWidth, '& .MuiDrawer-paper': { width: drawerWidth, boxSizing: 'border-box' } }}>
          {drawer}
        </Drawer>
      ) : (
        <Drawer variant="temporary" open={mobileOpen} onClose={() => setMobileOpen(false)} ModalProps={{ keepMounted: true }} sx={{ '& .MuiDrawer-paper': { width: drawerWidth, boxSizing: 'border-box' } }}>
          {drawer}
        </Drawer>
      )}

      <Box component="main" sx={{ flexGrow: 1, p: { xs: 2, sm: 3 }, pt: { xs: 11, sm: 12 }, width: isDesktop ? `calc(100% - ${drawerWidth}px)` : '100%' }}>
        <Outlet />
      </Box>
    </Box>
  );
}
