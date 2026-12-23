import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import type {
  AppAdmin,
  ContactAdmin,
  CreatedResponse,
  SaveAppRequest,
  SaveContactRequest,
} from '../contracts';
import { adminRequest } from './client';

/** CRUD for one /api/admin/{path} resource, with its cache keys. */
export interface AdminResource<TDto extends { id: number }, TSave> {
  keys: {
    all: readonly unknown[];
    list: readonly unknown[];
    item: (id: number) => readonly unknown[];
  };
  list: (signal?: AbortSignal) => Promise<TDto[]>;
  get: (id: number, signal?: AbortSignal) => Promise<TDto>;
  create: (body: TSave) => Promise<number>;
  update: (id: number, body: TSave) => Promise<void>;
  remove: (id: number) => Promise<void>;
}

export function createAdminResource<TDto extends { id: number }, TSave>(
  path: string,
): AdminResource<TDto, TSave> {
  const all = ['admin', path] as const;
  return {
    keys: { all, list: [...all, 'list'], item: (id) => [...all, 'item', id] },
    list: (signal) => adminRequest<TDto[]>('GET', `/${path}`, { signal }),
    get: (id, signal) => adminRequest<TDto>('GET', `/${path}/${id}`, { signal }),
    create: async (body) => (await adminRequest<CreatedResponse>('POST', `/${path}`, { body })).id,
    update: (id, body) => adminRequest<void>('PUT', `/${path}/${id}`, { body }),
    remove: (id) => adminRequest<void>('DELETE', `/${path}/${id}`),
  };
}

export const contactsResource = createAdminResource<ContactAdmin, SaveContactRequest>('contacts');
export const appsResource = createAdminResource<AppAdmin, SaveAppRequest>('apps');

export function useResourceList<TDto extends { id: number }, TSave>(
  resource: AdminResource<TDto, TSave>,
  enabled = true,
) {
  return useQuery({
    queryKey: resource.keys.list,
    queryFn: ({ signal }) => resource.list(signal),
    enabled,
  });
}

export function useResourceItem<TDto extends { id: number }, TSave>(
  resource: AdminResource<TDto, TSave>,
  id: number,
) {
  return useQuery({
    queryKey: resource.keys.item(id),
    queryFn: ({ signal }) => resource.get(id, signal),
  });
}

/** Creates (no id) or updates (id). Resolves with the item's id. */
export function useSaveResource<TDto extends { id: number }, TSave>(
  resource: AdminResource<TDto, TSave>,
  id?: number,
) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (body: TSave) => {
      if (id === undefined) return resource.create(body);
      await resource.update(id, body);
      return id;
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: resource.keys.all }),
  });
}

export function useDeleteResource<TDto extends { id: number }, TSave>(
  resource: AdminResource<TDto, TSave>,
) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: number) => resource.remove(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: resource.keys.all }),
  });
}
