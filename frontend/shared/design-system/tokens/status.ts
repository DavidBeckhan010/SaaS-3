export const employeeStatus = {
  pre_registration: { label: 'Pré-cadastro', value: 'pre_registration' },
  pending: { label: 'Pendente', value: 'pending' },
  active: { label: 'Ativo', value: 'active' },
  inactive: { label: 'Inativo', value: 'inactive' },
  terminated: { label: 'Desligado', value: 'terminated' },
} as const

export const employeeType = {
  employee: { label: 'Funcionário', value: 'employee' },
  intern: { label: 'Estagiário', value: 'intern' },
  contractor: { label: 'Consultor', value: 'contractor' },
  fellow: { label: 'Bolsista', value: 'fellow' },
} as const

export const workflowNodeType = {
  trigger: { label: 'Gatilho', value: 'trigger' },
  action: { label: 'Ação', value: 'action' },
  condition: { label: 'Condição', value: 'condition' },
  delay: { label: 'Aguardar', value: 'delay' },
} as const
