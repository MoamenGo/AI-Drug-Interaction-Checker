import { useQuery } from '@tanstack/react-query';
import { getDashboard } from '../api/drugApi';
import { SeverityBadge } from '../components/SeverityBadge';
import { AuditTable } from '../components/AuditTable';
import { Activity, AlertTriangle, Pill, BarChart3, Loader2 } from 'lucide-react';
import { useState } from 'react';
import type { InteractionCheckResponse } from '../types';
import { InteractionResult } from '../components/InteractionResult';

export function DashboardPage() {
  const [selectedRecord, setSelectedRecord] = useState<InteractionCheckResponse | null>(null);

  const { data: dashboard, isLoading } = useQuery({
    queryKey: ['dashboard'],
    queryFn: async () => {
      const response = await getDashboard();
      return response.data;
    },
    refetchInterval: 30000, // Refresh every 30 seconds
  });

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-20">
        <Loader2 className="h-8 w-8 text-indigo-400 animate-spin" />
      </div>
    );
  }

  const stats = [
    {
      label: 'Total Checks Today',
      value: dashboard?.totalChecksToday ?? 0,
      icon: Activity,
      color: 'text-blue-400',
      bgColor: 'bg-blue-500/10',
    },
    {
      label: 'Critical Alerts',
      value: dashboard?.criticalAlerts ?? 0,
      icon: AlertTriangle,
      color: 'text-red-400',
      bgColor: 'bg-red-500/10',
    },
    {
      label: 'Unique Drugs Checked',
      value: dashboard?.uniqueDrugsChecked ?? 0,
      icon: Pill,
      color: 'text-green-400',
      bgColor: 'bg-green-500/10',
    },
  ];

  return (
    <div className="max-w-6xl mx-auto">
      <div className="flex items-center gap-3 mb-8">
        <BarChart3 className="h-7 w-7 text-indigo-400" />
        <h1 className="text-2xl font-bold text-white">Dashboard</h1>
      </div>

      {/* Metric Cards */}
      <div className="grid md:grid-cols-3 gap-6 mb-8">
        {stats.map((stat) => (
          <div
            key={stat.label}
            className="bg-gray-800/40 backdrop-blur-sm border border-gray-700/50 rounded-2xl p-6 hover:border-gray-600/50 transition-colors"
          >
            <div className="flex items-center gap-3 mb-4">
              <div className={`p-2.5 rounded-xl ${stat.bgColor}`}>
                <stat.icon className={`h-5 w-5 ${stat.color}`} />
              </div>
              <span className="text-sm text-gray-400">{stat.label}</span>
            </div>
            <p className="text-3xl font-bold text-white">{stat.value}</p>
          </div>
        ))}
      </div>

      {/* Recent Interactions */}
      <div className="bg-gray-800/40 backdrop-blur-sm border border-gray-700/50 rounded-2xl p-6 mb-8">
        <h2 className="text-lg font-semibold text-white mb-4">Recent Interactions</h2>
        {dashboard?.recentInteractions && dashboard.recentInteractions.length > 0 ? (
          <div className="space-y-3">
            {dashboard.recentInteractions.slice(0, 5).map((record) => (
              <div
                key={record.id}
                onClick={() => setSelectedRecord(record)}
                className="flex items-center justify-between p-4 bg-gray-900/40 rounded-xl hover:bg-gray-900/60 cursor-pointer transition-colors"
              >
                <div className="flex items-center gap-4">
                  <div>
                    <span className="text-sm font-medium text-indigo-400">{record.drug1}</span>
                    <span className="text-gray-500 mx-2">+</span>
                    <span className="text-sm font-medium text-indigo-400">{record.drug2}</span>
                  </div>
                </div>
                <div className="flex items-center gap-4">
                  <SeverityBadge severity={record.severity} />
                  <span className="text-xs text-gray-500">
                    {new Date(record.checkedAt).toLocaleTimeString()}
                  </span>
                </div>
              </div>
            ))}
          </div>
        ) : (
          <p className="text-gray-500 text-center py-6">No interactions checked yet today.</p>
        )}
      </div>

      {/* Selected Record Detail */}
      {selectedRecord && (
        <InteractionResult result={selectedRecord} loading={false} />
      )}

      {/* Full History */}
      <div className="bg-gray-800/40 backdrop-blur-sm border border-gray-700/50 rounded-2xl p-6">
        <h2 className="text-lg font-semibold text-white mb-4">Interaction History</h2>
        <AuditTable onRowClick={setSelectedRecord} />
      </div>
    </div>
  );
}
