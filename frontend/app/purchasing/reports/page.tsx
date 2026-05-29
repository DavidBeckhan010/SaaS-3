'use client'

import { useQuery } from '@tanstack/react-query'
import { BarChart3, TrendingUp, Package, AlertTriangle, DollarSign, ShoppingCart, Monitor } from 'lucide-react'
import {
  BarChart, Bar, XAxis, YAxis, Tooltip, ResponsiveContainer, CartesianGrid,
  PieChart, Pie, Cell, Legend, LineChart, Line,
} from 'recharts'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { purchasingService } from '@/features/purchasing/services'
import { formatCurrency } from '@/features/purchasing/types'

const COLORS = ['#3b82f6', '#22c55e', '#f59e0b', '#ef4444', '#8b5cf6', '#ec4899']

export default function ReportsPage() {
  const { data: purchasingData } = useQuery({
    queryKey: ['purchasing-report'],
    queryFn: () => purchasingService.getPurchasingReport(),
  })

  const { data: assetData } = useQuery({
    queryKey: ['asset-report'],
    queryFn: () => purchasingService.getAssetReport(),
  })

  const { data: inventoryData } = useQuery({
    queryKey: ['inventory-report'],
    queryFn: () => purchasingService.getInventoryReport(),
  })

  const purchasing = purchasingData?.value
  const assets = assetData?.value
  const inventory = inventoryData?.value

  return (
    <DashboardShell>
      <PageHeader
        title="Relatórios"
        description="Métricas e indicadores de Compras, Patrimônio e Estoque"
      />

      <div className="space-y-6">
        {/* Purchasing Section */}
        <div>
          <h2 className="text-lg font-semibold flex items-center gap-2 mb-4">
            <ShoppingCart className="h-5 w-5" />
            Compras
          </h2>
          <div className="grid grid-cols-5 gap-4">
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Total</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold">{purchasing?.totalRequests ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Pendentes</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold text-amber-600">{purchasing?.pendingApproval ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Aprovadas</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold text-emerald-600">{purchasing?.approved ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Rejeitadas</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold text-red-600">{purchasing?.rejected ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Valor Total</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold">{formatCurrency(purchasing?.totalApprovedValue)}</p></CardContent>
            </Card>
          </div>

          <div className="grid grid-cols-2 gap-4 mt-4">
            {purchasing && purchasing.monthlyTrend.length > 0 && (
              <Card>
                <CardHeader><CardTitle className="text-sm">Tendência Mensal</CardTitle></CardHeader>
                <CardContent>
                  <div className="h-64">
                    <ResponsiveContainer width="100%" height="100%">
                      <BarChart data={purchasing.monthlyTrend}>
                        <CartesianGrid strokeDasharray="3 3" />
                        <XAxis dataKey="month" tick={{ fontSize: 11 }} />
                        <YAxis allowDecimals={false} />
                        <Tooltip />
                        <Bar dataKey="value" fill="#3b82f6" name="Valor" radius={[4, 4, 0, 0]} />
                      </BarChart>
                    </ResponsiveContainer>
                  </div>
                </CardContent>
              </Card>
            )}

            {purchasing && purchasing.priorityDistribution.length > 0 && (
              <Card>
                <CardHeader><CardTitle className="text-sm">Distribuição por Prioridade</CardTitle></CardHeader>
                <CardContent>
                  <div className="h-64">
                    <ResponsiveContainer width="100%" height="100%">
                      <PieChart>
                        <Pie data={purchasing.priorityDistribution} cx="50%" cy="50%" innerRadius={50} outerRadius={80} dataKey="count" nameKey="priority" label>
                          {purchasing.priorityDistribution.map((_, idx) => <Cell key={idx} fill={COLORS[idx % COLORS.length]} />)}
                        </Pie>
                        <Tooltip />
                        <Legend />
                      </PieChart>
                    </ResponsiveContainer>
                  </div>
                </CardContent>
              </Card>
            )}
          </div>
        </div>

        {/* Assets Section */}
        <div>
          <h2 className="text-lg font-semibold flex items-center gap-2 mb-4">
            <Monitor className="h-5 w-5" />
            Patrimônio
          </h2>
          <div className="grid grid-cols-5 gap-4">
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Total</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold">{assets?.totalAssets ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Disponíveis</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold text-emerald-600">{assets?.available ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Atribuídos</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold text-blue-600">{assets?.assigned ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Manutenção</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold text-amber-600">{assets?.inMaintenance ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Valor Total</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold">{formatCurrency(assets?.totalValue)}</p></CardContent>
            </Card>
          </div>

          {assets && assets.categoryDistribution.length > 0 && (
            <Card className="mt-4">
              <CardHeader><CardTitle className="text-sm">Distribuição por Categoria</CardTitle></CardHeader>
              <CardContent>
                <div className="h-64">
                  <ResponsiveContainer width="100%" height="100%">
                    <BarChart data={assets.categoryDistribution}>
                      <CartesianGrid strokeDasharray="3 3" />
                      <XAxis dataKey="category" tick={{ fontSize: 11 }} />
                      <YAxis allowDecimals={false} />
                        <Tooltip />
                        <Bar dataKey="value" fill="#22c55e" name="Valor" radius={[4, 4, 0, 0]} />
                    </BarChart>
                  </ResponsiveContainer>
                </div>
              </CardContent>
            </Card>
          )}
        </div>

        {/* Inventory Section */}
        <div>
          <h2 className="text-lg font-semibold flex items-center gap-2 mb-4">
            <Package className="h-5 w-5" />
            Estoque
          </h2>
          <div className="grid grid-cols-4 gap-4">
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Itens</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold">{inventory?.totalItems ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Estoque Baixo</CardTitle></CardHeader>
              <CardContent>
                <p className="text-2xl font-bold text-amber-600">{inventory?.lowStockItems ?? 0}</p>
              </CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Movimentações</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold">{inventory?.totalMovements ?? 0}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Quantidade Total</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold">{inventory?.totalQuantity ?? 0}</p></CardContent>
            </Card>
          </div>

          <div className="grid grid-cols-2 gap-4 mt-4">
            {inventory && inventory.lowStockItemsList.length > 0 && (
              <Card>
                <CardHeader><CardTitle className="text-sm">Itens com Estoque Baixo</CardTitle></CardHeader>
                <CardContent>
                  <div className="space-y-2">
                    {inventory.lowStockItemsList.map((item, idx) => (
                      <div key={idx} className="flex items-center justify-between border-b pb-2 last:border-0">
                        <div className="flex items-center gap-2">
                          <AlertTriangle className="h-4 w-4 text-amber-500" />
                          <span className="text-sm font-medium">{item.name}</span>
                        </div>
                        <div className="text-right">
                          <span className="text-sm text-destructive font-medium">{item.quantity}</span>
                          <span className="text-xs text-muted-foreground"> / {item.minimumStock} {item.unit}</span>
                        </div>
                      </div>
                    ))}
                  </div>
                </CardContent>
              </Card>
            )}

            {inventory && inventory.movementTypeDistribution.length > 0 && (
              <Card>
                <CardHeader><CardTitle className="text-sm">Movimentações por Tipo</CardTitle></CardHeader>
                <CardContent>
                  <div className="h-64">
                    <ResponsiveContainer width="100%" height="100%">
                      <PieChart>
                        <Pie data={inventory.movementTypeDistribution} cx="50%" cy="50%" innerRadius={50} outerRadius={80} dataKey="count" nameKey="type" label>
                          {inventory.movementTypeDistribution.map((_, idx) => <Cell key={idx} fill={COLORS[idx % COLORS.length]} />)}
                        </Pie>
                        <Tooltip />
                        <Legend />
                      </PieChart>
                    </ResponsiveContainer>
                  </div>
                </CardContent>
              </Card>
            )}
          </div>
        </div>
      </div>
    </DashboardShell>
  )
}
