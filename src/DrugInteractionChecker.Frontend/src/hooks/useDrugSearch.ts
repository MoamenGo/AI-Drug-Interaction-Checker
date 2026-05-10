import { useQuery } from '@tanstack/react-query';
import { searchDrugs } from '../api/drugApi';
import { useState, useEffect } from 'react';
import type { DrugSearchResult } from '../types';

export function useDrugSearch(query: string) {
  const [debouncedQuery, setDebouncedQuery] = useState(query);

  // 300ms debounce
  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedQuery(query);
    }, 300);

    return () => clearTimeout(timer);
  }, [query]);

  const { data, isLoading, error } = useQuery<DrugSearchResult[]>({
    queryKey: ['drugSearch', debouncedQuery],
    queryFn: async () => {
      if (!debouncedQuery || debouncedQuery.length < 2) return [];
      const response = await searchDrugs(debouncedQuery);
      return response.data;
    },
    enabled: debouncedQuery.length >= 2,
    staleTime: 1000 * 60 * 5, // 5 minutes
  });

  return {
    results: data ?? [],
    isLoading,
    error,
  };
}
