import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { getPatients, createPatient, getPatient } from '../api/drugApi';
import { useState } from 'react';
import { Users, Plus, X, Loader2 } from 'lucide-react';
import { SeverityBadge } from '../components/SeverityBadge';

export function PatientPage() {
  const [showForm, setShowForm] = useState(false);
  const [selectedPatientId, setSelectedPatientId] = useState<string | null>(null);
  const [fullName, setFullName] = useState('');
  const [dob, setDob] = useState('');
  const [mrn, setMrn] = useState('');
  const [page, setPage] = useState(1);
  const queryClient = useQueryClient();

  const { data: patientsData, isLoading } = useQuery({
    queryKey: ['patients', page],
    queryFn: async () => {
      const response = await getPatients(page, 10);
      return response.data;
    },
  });

  const { data: patientDetail } = useQuery({
    queryKey: ['patient', selectedPatientId],
    queryFn: async () => {
      if (!selectedPatientId) return null;
      const response = await getPatient(selectedPatientId);
      return response.data;
    },
    enabled: !!selectedPatientId,
  });

  const createMutation = useMutation({
    mutationFn: async () => {
      await createPatient({ fullName, dateOfBirth: dob, medicalRecordNumber: mrn || undefined });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['patients'] });
      setShowForm(false);
      setFullName('');
      setDob('');
      setMrn('');
    },
  });

  return (
    <div className="max-w-6xl mx-auto">
      <div className="flex items-center justify-between mb-8">
        <div className="flex items-center gap-3">
          <Users className="h-7 w-7 text-indigo-400" />
          <h1 className="text-2xl font-bold text-white">Patients</h1>
        </div>
        <button
          onClick={() => setShowForm(!showForm)}
          className="flex items-center gap-2 px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white rounded-xl transition-colors text-sm font-medium"
        >
          {showForm ? <X className="h-4 w-4" /> : <Plus className="h-4 w-4" />}
          {showForm ? 'Cancel' : 'Add Patient'}
        </button>
      </div>

      {/* Create Form */}
      {showForm && (
        <div className="bg-gray-800/40 backdrop-blur-sm border border-gray-700/50 rounded-2xl p-6 mb-8">
          <h2 className="text-lg font-semibold text-white mb-4">New Patient</h2>
          <div className="grid md:grid-cols-3 gap-4">
            <div>
              <label className="block text-sm text-gray-400 mb-1">Full Name</label>
              <input
                type="text"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                className="w-full px-4 py-2.5 bg-gray-800/50 border border-gray-700 rounded-xl text-white placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-indigo-500"
                placeholder="John Doe"
              />
            </div>
            <div>
              <label className="block text-sm text-gray-400 mb-1">Date of Birth</label>
              <input
                type="date"
                value={dob}
                onChange={(e) => setDob(e.target.value)}
                className="w-full px-4 py-2.5 bg-gray-800/50 border border-gray-700 rounded-xl text-white focus:outline-none focus:ring-2 focus:ring-indigo-500"
              />
            </div>
            <div>
              <label className="block text-sm text-gray-400 mb-1">Medical Record #</label>
              <input
                type="text"
                value={mrn}
                onChange={(e) => setMrn(e.target.value)}
                className="w-full px-4 py-2.5 bg-gray-800/50 border border-gray-700 rounded-xl text-white placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-indigo-500"
                placeholder="MRN-001"
              />
            </div>
          </div>
          <button
            onClick={() => createMutation.mutate()}
            disabled={!fullName || !dob || createMutation.isPending}
            className="mt-4 px-6 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white rounded-xl text-sm font-medium disabled:opacity-40 disabled:cursor-not-allowed transition-colors"
          >
            {createMutation.isPending ? 'Creating...' : 'Create Patient'}
          </button>
        </div>
      )}

      <div className="grid md:grid-cols-2 gap-6">
        {/* Patient List */}
        <div className="bg-gray-800/40 backdrop-blur-sm border border-gray-700/50 rounded-2xl p-6">
          <h2 className="text-lg font-semibold text-white mb-4">Patient List</h2>
          {isLoading ? (
            <div className="flex items-center justify-center py-8">
              <Loader2 className="h-6 w-6 text-indigo-400 animate-spin" />
            </div>
          ) : (
            <div className="space-y-2">
              {(patientsData?.items ?? []).map((patient: any) => (
                <div
                  key={patient.id}
                  onClick={() => setSelectedPatientId(patient.id)}
                  className={`p-4 rounded-xl cursor-pointer transition-colors ${
                    selectedPatientId === patient.id
                      ? 'bg-indigo-600/20 border border-indigo-500/30'
                      : 'bg-gray-900/40 hover:bg-gray-900/60 border border-transparent'
                  }`}
                >
                  <p className="text-sm font-medium text-white">{patient.fullName}</p>
                  <div className="flex items-center gap-3 mt-1">
                    <span className="text-xs text-gray-500">
                      DOB: {new Date(patient.dateOfBirth).toLocaleDateString()}
                    </span>
                    {patient.medicalRecordNumber && (
                      <span className="text-xs text-gray-500">MRN: {patient.medicalRecordNumber}</span>
                    )}
                  </div>
                </div>
              ))}
              {(patientsData?.items ?? []).length === 0 && (
                <p className="text-gray-500 text-center py-8">No patients found.</p>
              )}
            </div>
          )}
        </div>

        {/* Patient Detail */}
        <div className="bg-gray-800/40 backdrop-blur-sm border border-gray-700/50 rounded-2xl p-6">
          <h2 className="text-lg font-semibold text-white mb-4">Patient Details</h2>
          {patientDetail ? (
            <div>
              <div className="mb-6">
                <h3 className="text-xl font-bold text-white">{patientDetail.fullName}</h3>
                <p className="text-sm text-gray-400 mt-1">
                  DOB: {new Date(patientDetail.dateOfBirth).toLocaleDateString()}
                </p>
                {patientDetail.medicalRecordNumber && (
                  <p className="text-sm text-gray-400">MRN: {patientDetail.medicalRecordNumber}</p>
                )}
              </div>

              {/* Medications */}
              {patientDetail.medications?.length > 0 && (
                <div className="mb-6">
                  <h4 className="text-sm font-semibold text-gray-300 mb-2">Current Medications</h4>
                  <div className="flex flex-wrap gap-2">
                    {patientDetail.medications.map((med: any) => (
                      <span key={med.id} className="px-3 py-1 bg-indigo-600/20 text-indigo-400 rounded-full text-xs">
                        {med.name}
                      </span>
                    ))}
                  </div>
                </div>
              )}

              {/* Interaction History */}
              {patientDetail.interactionHistory?.length > 0 && (
                <div>
                  <h4 className="text-sm font-semibold text-gray-300 mb-2">Interaction History</h4>
                  <div className="space-y-2">
                    {patientDetail.interactionHistory.map((record: any) => (
                      <div key={record.id} className="p-3 bg-gray-900/40 rounded-xl">
                        <div className="flex items-center justify-between">
                          <span className="text-sm text-white">
                            {record.drug1Name} + {record.drug2Name}
                          </span>
                          <SeverityBadge severity={record.severity} />
                        </div>
                        <p className="text-xs text-gray-500 mt-1">
                          {new Date(record.checkedAt).toLocaleString()}
                        </p>
                      </div>
                    ))}
                  </div>
                </div>
              )}
            </div>
          ) : (
            <p className="text-gray-500 text-center py-8">Select a patient to view details.</p>
          )}
        </div>
      </div>
    </div>
  );
}
