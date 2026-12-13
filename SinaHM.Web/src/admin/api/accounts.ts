import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import type {
  ChangePasswordRequest,
  CreatedResponse,
  CreateUserRequest,
  UserAdmin,
} from '../contracts';
import { adminRequest } from './client';

const usersKey = ['admin', 'users'] as const;
export function useUsers() {
  return useQuery({
    queryKey: usersKey,
    queryFn: ({ signal }) => adminRequest<UserAdmin[]>('GET', '/users', { signal }),
  });
}
export function useCreateUser() {
  const cache = useQueryClient();
  return useMutation({
    mutationFn: (body: CreateUserRequest) =>
      adminRequest<CreatedResponse>('POST', '/users', { body }),
    onSuccess: () => cache.invalidateQueries({ queryKey: usersKey }),
  });
}
export function useDeleteUser() {
  const cache = useQueryClient();
  return useMutation({
    mutationFn: (id: number) => adminRequest<void>('DELETE', `/users/${id}`),
    onSuccess: () => cache.invalidateQueries({ queryKey: usersKey }),
  });
}
export function changePassword(body: ChangePasswordRequest) {
  return adminRequest<void>('PUT', '/users/me/password', { body });
}
