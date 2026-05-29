'use client'

import { useParams, useRouter } from 'next/navigation'
import { useQuery } from '@tanstack/react-query'
import { ArrowLeft, FileText } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { formsService } from '@/features/forms/services'
import { parseSchema, fieldLabelsMap } from '@/features/forms/types'
import { formatDate } from '@/shared/lib/utils'
import { useMemo, useState } from 'react'

export default function SubmissionsPage() {
  const { id } = useParams<{ id: string }>()
  const router = useRouter()
  const [selectedSubmission, setSelectedSubmission] = useState<string | null>(null)

  const { data: formData } = useQuery({
    queryKey: ['form', id],
    queryFn: () => formsService.getById(id),
  })

  const { data: submissionsData, isLoading } = useQuery({
    queryKey: ['submissions', id],
    queryFn: () => formsService.getSubmissions(id),
  })

  const form = formData?.value
  const submissions = submissionsData?.value ?? []

  const fieldLabels = useMemo(() => {
    if (!form?.schemaJson) return {} as Record<string, string>
    return fieldLabelsMap(parseSchema(form.schemaJson))
  }, [form?.schemaJson])

  const selectedSubmissionData = selectedSubmission
    ? submissions.find((s) => s.id === selectedSubmission)
    : null

  if (!form) {
    return (
      <DashboardShell>
        <div className="flex items-center justify-center py-12 text-muted-foreground">Carregando...</div>
      </DashboardShell>
    )
  }

  return (
    <DashboardShell>
      <div className="flex items-center gap-4 mb-6">
        <Button variant="ghost" size="icon-sm" onClick={() => router.push(`/forms/${id}`)}>
          <ArrowLeft className="h-4 w-4" />
        </Button>
        <div>
          <h1 className="text-xl font-semibold">Respostas - {form.name}</h1>
          <p className="text-sm text-muted-foreground">{submissions.length} resposta(s)</p>
        </div>
      </div>

      {submissions.length === 0 && !isLoading && (
        <div className="flex items-center justify-center py-12 border-2 border-dashed rounded-lg text-muted-foreground text-sm">
          Nenhuma resposta recebida ainda.
        </div>
      )}

      {submissions.length > 0 && (
        <div className="grid grid-cols-3 gap-6">
          <div className="col-span-1 space-y-2">
            {submissions.map((sub) => (
              <button
                key={sub.id}
                onClick={() => setSelectedSubmission(sub.id)}
                className={`w-full text-left p-3 rounded-lg border text-sm transition-colors ${
                  selectedSubmission === sub.id
                    ? 'border-primary bg-primary/5'
                    : 'hover:bg-accent'
                }`}
              >
                <div className="font-medium truncate">{sub.submittedBy}</div>
                <div className="text-xs text-muted-foreground mt-1">
                  {formatDate(sub.createdAt)}
                </div>
                <Badge variant="secondary" className="mt-1 text-xs">
                  {sub.status}
                </Badge>
              </button>
            ))}
          </div>

          <div className="col-span-2">
            {selectedSubmissionData ? (
              <div className="rounded-lg border p-6 space-y-4">
                <div className="flex items-center justify-between">
                  <h3 className="font-medium">Detalhes da Resposta</h3>
                  <Badge variant="outline">{formatDate(selectedSubmissionData.createdAt)}</Badge>
                </div>
                <div className="space-y-4">
                  {Object.entries(selectedSubmissionData.values).map(([fieldId, value]) => (
                    <div key={fieldId}>
                      <label className="text-xs font-medium text-muted-foreground">
                        {fieldLabels[fieldId] ?? fieldId}
                      </label>
                      <p className="text-sm mt-0.5">{value || '-'}</p>
                    </div>
                  ))}
                </div>
              </div>
            ) : (
              <div className="flex items-center justify-center py-12 border rounded-lg text-muted-foreground text-sm">
                <FileText className="h-5 w-5 mr-2" />
                Selecione uma resposta para visualizar
              </div>
            )}
          </div>
        </div>
      )}
    </DashboardShell>
  )
}
