import { useSyncExternalStore } from 'react';
import { getAuthState, subscribe, type AuthState } from './session';

export function useAuthState(): AuthState {
  return useSyncExternalStore(subscribe, getAuthState);
}
