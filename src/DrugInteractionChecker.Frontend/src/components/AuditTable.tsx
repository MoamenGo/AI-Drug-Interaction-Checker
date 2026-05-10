import { useQuery } from '@tanstack/react-query';
import { getInteractionHistory } from '../api/drugApi';
import { SeverityBadge } from './SeverityBadge';
import { useState } from 'react';
import { ChevronLeft, ChevronRight, Loader2 } from 'lucide-react';
import type { InteractionCheckResponse } from '../types';

interface AuditTableProps {
  onRowClick?: (record: InteractionCheckResponse) => void;
}

export function AuditTable({ onRowClick }: AuditTableProps) {
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const { data, isLoading } = useQuery({
    queryKey: ['interactionHistory', page],
    queryFn: async () => {
      const response = await getInteractionHistory(page, pageSize);
      return response.data;
    },
  });

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-12">
        <Loader2 className="h-6 w-6 text-indigo-400 animate-spin" />
        <span className="ml-2 text-gray-400">Loading history...</span>
      </div>
    );
  }

  const items = data?.items ?? [];
  const totalCount = data?.totalCount ?? 0;
  const totalPages = Math.ceil(totalCount / pageSize);

  return (
    <div>
      <div className="overflow-x-auto">
        <table className="w-full">
          <thead>
            <tr className="border-b border-gray-700/50">
              <th className="text-left py-3 px-4 text-xs font-semibold text-gray-400 uppercase tracking-wider">Date</th>
              <th className="text-left py-3 px-4 text-xs font-semibold text-gray-400 uppercase tracking-wider">Drug 1</th>
              <th className="text-left py-3 px-4 text-xs font-semibold text-gray-400 uppercase tracking-wider">Drug 2</th>
              <th className="text-left py-3 px-4 text-xs font-semibold text-gray-400 uppercase tracking-wider">Severity</th>
              <th className="text-left py-3 px-4 text-xs font-semibold text-gray-400 uppercase tracking-wider">Pharmacist</th>
            </tr>
          </thead>
          <tbody>
            {items.map((record) => (
              <tr
                key={record.id}
                onClick={() => onRowClick?.(record)}
                className="border-b border-gray-700/30 hover:bg-gray-800/40 cursor-pointer transition-colors"
              >
                <td className="py-3 px-4 text-sm text-gray-400">
                  {new Date(record.checkedAt).toLocaleDateString()}
                </td>
                <td className="py-3 px-4 text-sm text-white font-medium">{record.drug1}</td>
                <td className="py-3 px-4 text-sm text-white font-medium">{record.drug2}</td>
                <td className="py-3 px-4">
                  <SeverityBadge severity={record.severity} />
                </td>
                <td className="py-3 px-4 text-sm text-gray-400">{record.checkedBy || '-'}</td>
              </tr>
            ))}
            {items.length === 0 && (
              <tr>
                <td colSpan={5} className="py-8 text-center text-gray-500">
                  No interaction checks found.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {/* Pagination */}
      {totalPages > 1 && (
        <div className="flex items-center justify-between mt-4 px-4">
          <span className="text-sm text-gray-500">
            Page {page} of {totalPages} ({totalCount} total)
          </span>
          <div className="flex gap-2">
            <button
              onClick={() => setPage((p) => Math.max(1, p - 1))}
              disabled={page === 1}
              className="p-2 rounded-lg bg-gray-800 text-gray-400 hover:bg-gray-700 disabled:opacity-30 disabled:cursor-not-allowed transition-colors"
            >
              <ChevronLeft className="h-4 w-4" />
            </button>
            <button
              onClick={() => setPage((p) => Math.min(totalPages, p + 1))}
              disabled={page === totalPages}
              className="p-2 rounded-lg bg-gray-800 text-gray-400 hover:bg-gray-700 disabled:opacity-30 disabled:cursor-not-allowed transition-colors"
            >
              <ChevronRight className="h-4 w-4" />
            </button>
          </div>
        </div>
      )}
    </div>
  );
}
