import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface VendorSummary {
  vendorId: number;
  vendorName: string;
  email: string | null;
  invoiceCount: number;
  totalAmount: number;
}

export interface PurchaseOrderLineDetail {
  lineId: number;
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface PurchaseOrderDetail {
  purchaseOrderId: number;
  vendorId: number;
  orderDate: string;
  status: string;
  totalAmount: number;
  lines: PurchaseOrderLineDetail[];
}

export interface InvoiceDetail {
  invoiceId: number;
  invoiceNumber: string;
  vendorId: number;
  purchaseOrderId: number;
  invoiceDate: string;
  dueDate: string;
  totalAmount: number;
  status: string;
}

export interface ReportSummary {
  totalVendors: number | null;
  totalPurchaseOrders: number | null;
  totalInvoices: number | null;
  totalAmount: number | null;
}

export interface InvoiceReport {
  currency: string;
  vendors: VendorSummary[];
  purchaseOrders: PurchaseOrderDetail[];
  invoices: InvoiceDetail[];
  summary: ReportSummary;
}

export interface SubmissionResponse {
  success: boolean;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class ReportApiService {
  private readonly baseUrl: string = '/api/report';

  constructor(private readonly http: HttpClient) {}

  getPreview(): Observable<InvoiceReport> {
    return this.http.get<InvoiceReport>(`${this.baseUrl}/preview`);
  }

  submit(): Observable<SubmissionResponse> {
    return this.http.post<SubmissionResponse>(`${this.baseUrl}/submit`, {});
  }
}
