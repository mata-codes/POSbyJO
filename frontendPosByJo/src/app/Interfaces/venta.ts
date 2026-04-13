import { DetalleVenta } from "./detalle-venta"

export interface Venta {
  idVenta?: number,
  numerDocumento?: string,
  tipoPago: string,
  fechaRegistro: string,
  totalTexto: string,
  detalleVenta: DetalleVenta[]
}
