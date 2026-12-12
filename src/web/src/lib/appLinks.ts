import { useQuery } from '@tanstack/react-query';
import { api } from './api';

/** Links to companion apps, from the server's settings. A null URL hides that link. */
export interface AppLinks {
  zlapiUrl: string | null;
}

/** Public, so the login page can use it before anyone signs in. */
export function useAppLinks() {
  return useQuery({
    queryKey: ['app-links'],
    queryFn: () => api.get<AppLinks>('/api/links'),
    staleTime: Infinity,
    retry: false,
  });
}
