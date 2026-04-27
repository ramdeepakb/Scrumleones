import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import {
  ReportApiService,
  InvoiceReport,
  SubmissionResponse,
} from '../../services/report-api.service';

@Component({
  selector: 'app-report',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatTableModule,
    MatProgressSpinnerModule,
    MatChipsModule,
    MatIconModule,
    MatSnackBarModule,
  ],
  templateUrl: './report.component.html',
  styleUrl: './report.component.scss',
})
export class ReportComponent {
  report: InvoiceReport | null = null;
  submissionResult: SubmissionResponse | null = null;
  loading: boolean = false;
  submitting: boolean = false;

  vendorColumns: string[] = [
    'vendorId',
    'vendorName',
    'email',
    'invoiceCount',
    'totalAmount',
  ];
  invoiceColumns: string[] = [
    'invoiceId',
    'invoiceNumber',
    'vendorId',
    'totalAmount',
    'status',
  ];
  poColumns: string[] = [
    'purchaseOrderId',
    'vendorId',
    'orderDate',
    'totalAmount',
    'status',
    'linesCount',
  ];

  constructor(
    private readonly reportApi: ReportApiService,
    private readonly snackBar: MatSnackBar,
  ) {}

  loadPreview(): void {
    this.loading = true;
    this.reportApi.getPreview().subscribe({
      next: (report: InvoiceReport) => {
        this.report = report;
        this.loading = false;
      },
      error: (err: Error) => {
        this.loading = false;
        this.snackBar.open(`Failed to load report: ${err.message}`, 'Close', {
          duration: 5000,
        });
      },
    });
  }

  submitReport(): void {
    this.submitting = true;
    this.submissionResult = null;
    this.reportApi.submit().subscribe({
      next: (res: SubmissionResponse) => {
        this.submissionResult = res;
        this.submitting = false;
        this.snackBar.open(
          res.success
            ? 'Submission succeeded'
            : `Submission failed: ${res.message}`,
          'Close',
          { duration: 5000 },
        );
      },
      error: (err: Error) => {
        this.submitting = false;
        this.snackBar.open(`Submit failed: ${err.message}`, 'Close', {
          duration: 5000,
        });
      },
    });
  }
}
