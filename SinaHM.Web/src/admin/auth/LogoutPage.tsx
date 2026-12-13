import { useEffect } from 'react';
import { Navigate } from 'react-router';
import { useQueryClient } from '@tanstack/react-query';
import { signOut } from './session';

/**
 * Sign-out is a route, so it goes through the unsaved-changes check like any other navigation:
 * the session only ends once the page with the form has actually been left.
 */
export default function LogoutPage() {
  const queryClient = useQueryClient();
  useEffect(() => {
    signOut();
    queryClient.clear(); // No admin data stays in memory for the next person at this browser.
  }, [queryClient]);
  return <Navigate to="/admin/login" replace />;
}
