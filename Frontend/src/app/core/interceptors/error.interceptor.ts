import { Injectable } from '@angular/core';
import { HttpEvent, HttpHandler, HttpInterceptor, HttpRequest, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { MatSnackBar } from '@angular/material/snack-bar';

@Injectable()
export class ErrorInterceptor implements HttpInterceptor {

  constructor(private snackBar: MatSnackBar) {}

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(req).pipe(
      catchError((error: HttpErrorResponse) => {
        let message = 'Something went wrong!';
        if (error.status === 0) message = 'Backend not reachable.';
        else if (error.status >= 500) message = 'Server error occurred.';
        else if (error.status === 404) message = 'Resource not found.';
        else if (error.error?.message) message = error.error.message;

        this.snackBar.open(message, 'Close', {
          duration: 3000,
          panelClass: ['bg-red-600', 'text-white']
        });

        return throwError(() => error);
      })
    );
  }
}
