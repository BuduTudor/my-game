import { HttpClient } from "@angular/common/http";
import { map } from "rxjs/operators";
import { Observable } from "rxjs";
import { PaginatedResult } from "@/src/app/shared/models/paginated-result";

export function paginate<T>(httpClient: HttpClient, url: string, page: number = 1, pageSize: number = 10): Observable<PaginatedResult<T>> {
  return httpClient.get<T[]>(`${url}?page=${page}&pageSize=${pageSize}`, { observe: 'response' })
    .pipe(
      map(x => {
        const paginationValue = x.headers.get('x-pagination') || '0';
        const result = x.body || [];
        const totalItemsCount = !isNaN(parseInt(paginationValue[0])) ? parseInt(paginationValue[0]) : result.length;

        return <PaginatedResult<T>>{
          items: result,
          totalItems: totalItemsCount
        };
      })
    );
}
