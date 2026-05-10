import { cn } from '../lib/utils';

type Severity = 'None' | 'Mild' | 'Moderate' | 'Severe' | 'Critical';

interface SeverityBadgeProps {
  severity: Severity;
  className?: string;
}

const severityConfig: Record<Severity, { bg: string; text: string; label: string }> = {
  None: { bg: 'bg-gray-100 dark:bg-gray-800', text: 'text-gray-600 dark:text-gray-400', label: 'None' },
  Mild: { bg: 'bg-blue-100 dark:bg-blue-900/30', text: 'text-blue-700 dark:text-blue-400', label: 'Mild' },
  Moderate: { bg: 'bg-yellow-100 dark:bg-yellow-900/30', text: 'text-yellow-700 dark:text-yellow-400', label: 'Moderate' },
  Severe: { bg: 'bg-orange-100 dark:bg-orange-900/30', text: 'text-orange-700 dark:text-orange-400', label: 'Severe' },
  Critical: { bg: 'bg-red-100 dark:bg-red-900/30', text: 'text-red-700 dark:text-red-400', label: 'Critical' },
};

export function SeverityBadge({ severity, className }: SeverityBadgeProps) {
  const config = severityConfig[severity] || severityConfig.None;

  return (
    <span
      className={cn(
        'inline-flex items-center rounded-full px-3 py-1 text-xs font-semibold',
        config.bg,
        config.text,
        className
      )}
    >
      <span
        className={cn(
          'mr-1.5 h-2 w-2 rounded-full',
          severity === 'None' && 'bg-gray-400',
          severity === 'Mild' && 'bg-blue-500',
          severity === 'Moderate' && 'bg-yellow-500',
          severity === 'Severe' && 'bg-orange-500',
          severity === 'Critical' && 'bg-red-500 animate-pulse'
        )}
      />
      {config.label}
    </span>
  );
}
