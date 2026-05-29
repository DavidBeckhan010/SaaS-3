import { z } from 'zod'

export const purchaseRequestSchema = z.object({
  title: z.string().min(1, 'Título é obrigatório').max(200),
  description: z.string().optional(),
  priority: z.string().min(1, 'Prioridade é obrigatória'),
  justification: z.string().optional(),
  neededByDate: z.string().optional(),
  items: z.array(z.object({
    productName: z.string().min(1, 'Nome do produto é obrigatório'),
    quantity: z.coerce.number().int().min(1, 'Quantidade deve ser maior que 0'),
    unit: z.string().min(1, 'Unidade é obrigatória'),
    estimatedPrice: z.coerce.number().min(0, 'Preço deve ser maior ou igual a 0'),
    notes: z.string().optional(),
  })).min(1, 'Pelo menos um item é obrigatório'),
})

export type PurchaseRequestFormData = z.infer<typeof purchaseRequestSchema>
