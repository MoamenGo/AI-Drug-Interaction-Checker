import { useMutation } from '@tanstack/react-query';
import { checkInteraction } from '../api/drugApi';
import type { InteractionCheckRequest, InteractionCheckResponse } from '../types';

export function useInteractionCheck() {
  const mutation = useMutation<InteractionCheckResponse, Error, InteractionCheckRequest>({
    mutationFn: async (data) => {
      const response = await checkInteraction(data);
      return response.data;
    },
  });

  return {
    check: mutation.mutate,
    checkAsync: mutation.mutateAsync,
    isChecking: mutation.isPending,
    result: mutation.data ?? null,
    error: mutation.error,
    reset: mutation.reset,
  };
}
