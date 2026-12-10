import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin, of } from 'rxjs';
import { environment } from '../../environments/environment';

interface PriceList {
  id: string; name: string; startsAt: string; endsAt: string | null; isActive: boolean; status: string;
  sourceType: string; sourcePriceListId: string | null; adjustmentType: string; adjustmentValue: number;
  isPercentage: boolean; roundingUnit: number; autoUpdateFromSource: boolean; includeSourceProducts: boolean;
  allowMissingProducts: boolean; warnOnMissingProducts: boolean; branchIds: string[]; customerGroups: string[];
  creatorIds: string[]; itemCount: number; isCommon?: boolean;
}
interface PriceRow { id: string; sku: string; name: string; categoryPath: string | null; costPrice: number | null;
  salePrice: number | null; price: number | null; included: boolean; stock?: number | null; prices?: Record<string, number | null>; }
interface ProductPage { items: PriceRow[]; total: number; page: number; pageSize: number; }
interface PriceListDraft {
  name: string; startsAt: string; endsAt: string; isActive: boolean; sourceType: string; sourcePriceListId: string;
  adjustmentType: string; adjustmentValue: number; isPercentage: boolean; roundingUnit: number;
  autoUpdateFromSource: boolean; includeSourceProducts: boolean; allowMissingProducts: boolean;
  warnOnMissingProducts: boolean; branchIdsText: string; customerGroupsText: string; creatorIdsText: string;
}

const emptyDraft = (): PriceListDraft => ({
  name: '', startsAt: new Date().toISOString().slice(0, 16), endsAt: '', isActive: true,
  sourceType: 'SalePrice', sourcePriceListId: '', adjustmentType: 'Subtract', adjustmentValue: 0,
  isPercentage: true, roundingUnit: 1, autoUpdateFromSource: false, includeSourceProducts: false,
  allowMissingProducts: true, warnOnMissingProducts: true, branchIdsText: '', customerGroupsText: '', creatorIdsText: '',
});
const COMMON_PRICE_LIST: PriceList = {
  id: '__common__', name: 'Bảng giá chung', startsAt: '', endsAt: null, isActive: true, status: 'Active',
  sourceType: 'SalePrice', sourcePriceListId: null, adjustmentType: 'Add', adjustmentValue: 0,
  isPercentage: false, roundingUnit: 1, autoUpdateFromSource: false, includeSourceProducts: false,
  allowMissingProducts: true, warnOnMissingProducts: true, branchIds: [], customerGroups: [], creatorIds: [],
  itemCount: 0, isCommon: true,
};

@Component({
  selector: 'app-pricing', standalone: true, imports: [FormsModule],
  templateUrl: './pricing.component.html', styleUrl: './pricing.component.css',
})
export class PricingComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/v1/price-lists`;
  readonly pageSize = 15;
  readonly lists = signal<PriceList[]>([]);
  readonly displayLists = computed(() => [{ ...COMMON_PRICE_LIST, itemCount: this.totalProducts() }, ...this.lists()]);
  readonly filteredDisplayLists = computed(() => {
    const term = this.listPickerQuery().trim().toLocaleLowerCase('vi-VN');
    return this.displayLists().filter(list => !term || list.name.toLocaleLowerCase('vi-VN').includes(term));
  });
  readonly selectedIds = signal<string[]>([COMMON_PRICE_LIST.id]);
  readonly pendingSelectedIds = signal<string[]>([COMMON_PRICE_LIST.id]);
  readonly listPickerOpen = signal(false);
  readonly listPickerQuery = signal('');
  readonly rows = signal<PriceRow[]>([]);
  readonly totalProducts = signal(0);
  readonly page = signal(1);
  readonly search = signal('');
  readonly skuFilter = signal('');
  readonly nameFilter = signal('');
  readonly categoryFilter = signal('');
  readonly stockFilter = signal('all');
  readonly compareOperator = signal('');
  readonly compareField = signal<'' | 'costPrice' | 'salePrice'>('');
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly error = signal('');
  readonly dialogOpen = signal(false);
  readonly editingId = signal<string | null>(null);
  readonly activeTab = signal<'info' | 'scope'>('info');
  readonly draft = signal<PriceListDraft>(emptyDraft());
  private searchTimer?: ReturnType<typeof setTimeout>;
  readonly filteredRows = computed(() => {
    const term = this.search().trim().toLocaleLowerCase('vi-VN');
    const category = this.categoryFilter().trim().toLocaleLowerCase('vi-VN');
    const sku = this.skuFilter().trim().toLocaleLowerCase('vi-VN');
    const name = this.nameFilter().trim().toLocaleLowerCase('vi-VN');
    const operator = this.compareOperator();
    const field = this.compareField();
    const stock = this.stockFilter();
    return this.rows().filter(row => {
      if (term && !`${row.sku} ${row.name}`.toLocaleLowerCase('vi-VN').includes(term)) return false;
      if (sku && !row.sku.toLocaleLowerCase('vi-VN').includes(sku)) return false;
      if (name && !row.name.toLocaleLowerCase('vi-VN').includes(name)) return false;
      if (category && !row.categoryPath?.toLocaleLowerCase('vi-VN').includes(category)) return false;
      if (stock === 'in-stock' && !(row.stock && row.stock > 0)) return false;
      if (stock === 'out-of-stock' && (row.stock ?? 0) > 0) return false;
      if (!operator || !field) return true;
      const baseline = row[field];
      const priceValues = this.selectedIds().map(id => row.prices?.[id]).filter((price): price is number => price != null);
      if (baseline == null || !priceValues.length) return false;
      return priceValues.some(price => operator === '<' ? price < baseline : operator === '<=' ? price <= baseline : operator === '=' ? price === baseline : price > baseline);
    });
  });
  readonly selectedLists = computed(() => this.selectedIds().map(id => this.displayLists().find(list => list.id === id)).filter((x): x is PriceList => !!x));
  readonly selectedCustomLists = computed(() => this.selectedLists().filter(list => !list.isCommon));
  readonly pageTitle = computed(() => this.selectedCustomLists().length === 1
    ? this.selectedCustomLists()[0].name
    : this.selectedCustomLists().length > 1 ? `${this.selectedCustomLists().length} bảng giá` : 'Bảng giá chung');

  ngOnInit(): void { this.loadLists(); }

  ngOnDestroy(): void { if (this.searchTimer) clearTimeout(this.searchTimer); }

  loadLists(): void {
    this.http.get<PriceList[]>(this.baseUrl).subscribe({
      next: lists => {
        this.lists.set(lists);
        if (this.selectedIds().length === 1 && this.selectedIds()[0] === COMMON_PRICE_LIST.id && lists.length)
          this.setSelected([COMMON_PRICE_LIST.id, lists[0].id]);
        else if (!this.selectedIds().length) this.setSelected([COMMON_PRICE_LIST.id, ...(lists.length ? [lists[0].id] : [])]);
        else this.setSelected(this.selectedIds());
      },
      error: error => { this.error.set(this.messageOf(error, 'Không tải được bảng giá.')); this.setSelected([COMMON_PRICE_LIST.id]); },
    });
  }

  setSearch(value: string): void {
    this.search.set(value);
    this.page.set(1);
    if (this.searchTimer) clearTimeout(this.searchTimer);
    this.searchTimer = setTimeout(() => this.setSelected(this.selectedIds()), 250);
  }

  changePage(offset: number): void {
    this.page.update(value => Math.max(1, value + offset));
    this.setSelected(this.selectedIds());
  }

  openListPicker(): void {
    if (!this.listPickerOpen()) this.pendingSelectedIds.set(this.selectedIds());
    this.listPickerQuery.set('');
    this.listPickerOpen.set(true);
  }

  closeListPicker(): void { this.listPickerOpen.set(false); }

  togglePendingList(id: string, checked: boolean): void {
    let ids = this.pendingSelectedIds().filter(value => value !== id);
    if (checked) ids = [...ids, id].slice(-5);
    this.pendingSelectedIds.set(ids);
  }

  selectAllPriceLists(): void {
    this.pendingSelectedIds.set(this.filteredDisplayLists().slice(0, 5).map(list => list.id));
  }

  applyPriceListSelection(): void {
    this.listPickerOpen.set(false);
    this.setSelected(this.pendingSelectedIds());
  }

  removeSelectedList(id: string): void {
    this.setSelected(this.selectedIds().filter(value => value !== id));
  }

  private setSelected(ids: string[]): void {
    this.selectedIds.set(ids);
    this.rows.set([]);
    if (!ids.length) return;
    this.loading.set(true);
    const calls = ids.filter(id => id !== COMMON_PRICE_LIST.id)
      .map(id => this.http.get<PriceRow[]>(`${this.baseUrl}/${id}/items`, {
        params: this.search().trim() ? { search: this.search().trim() } : {},
      }));
    const productCall = this.http.get<ProductPage>(`${environment.apiUrl}/api/v1/products`, {
      params: {
        page: this.page(), pageSize: this.pageSize,
        ...(this.search().trim() ? { search: this.search().trim() } : {}),
      },
    });
    forkJoin(calls.length ? calls : [of([] as PriceRow[])]).subscribe({
      next: results => {
        const mergeResults = (baseRows: PriceRow[] = []) => {
        const merged = new Map<string, PriceRow>();
        baseRows.forEach(item => {
          const row = { ...item, prices: { [COMMON_PRICE_LIST.id]: item.salePrice } };
          merged.set(item.id, row);
        });
        const customIds = ids.filter(id => id !== COMMON_PRICE_LIST.id);
        (calls.length ? results : []).forEach((items, i) => items.forEach(item => {
          const row = merged.get(item.id) ?? { ...item, prices: {} };
          row.prices![customIds[i]] = item.price;
          merged.set(item.id, row);
        }));
        this.rows.set([...merged.values()]); this.loading.set(false);
        };
        productCall.subscribe({
          next: page => {
            this.totalProducts.set(page.total);
            mergeResults(page.items);
          },
          error: error => { this.loading.set(false); this.error.set(this.messageOf(error, 'Không tải được danh sách hàng hóa.')); },
        });
      },
      error: error => { this.loading.set(false); this.error.set(this.messageOf(error, 'Không tải được chi tiết bảng giá.')); },
    });
  }

  openCreate(): void { this.listPickerOpen.set(false); this.editingId.set(null); this.draft.set(emptyDraft()); this.activeTab.set('info'); this.dialogOpen.set(true); }

  openEdit(list: PriceList): void {
    this.listPickerOpen.set(false);
    this.editingId.set(list.id);
    this.draft.set({
      ...emptyDraft(), ...list,
      startsAt: list.startsAt.slice(0, 16), endsAt: list.endsAt?.slice(0, 16) ?? '',
      branchIdsText: list.branchIds.join(', '), customerGroupsText: list.customerGroups.join(', '),
      creatorIdsText: list.creatorIds.join(', '), sourcePriceListId: list.sourcePriceListId ?? '',
    });
    this.activeTab.set('info'); this.dialogOpen.set(true);
  }

  saveList(): void {
    const draft = this.draft();
    if (!draft.name.trim()) { this.error.set('Nhập tên bảng giá trước khi lưu.'); return; }
    const body = {
      name: draft.name.trim(), startsAt: new Date(draft.startsAt).toISOString(), endsAt: draft.endsAt ? new Date(draft.endsAt).toISOString() : null,
      isActive: draft.isActive, sourceType: draft.sourceType, sourcePriceListId: draft.sourcePriceListId || null,
      adjustmentType: draft.adjustmentType, adjustmentValue: Number(draft.adjustmentValue), isPercentage: draft.isPercentage,
      roundingUnit: Number(draft.roundingUnit), autoUpdateFromSource: draft.autoUpdateFromSource,
      includeSourceProducts: draft.includeSourceProducts, allowMissingProducts: draft.allowMissingProducts,
      warnOnMissingProducts: draft.warnOnMissingProducts, branchIds: this.csv(draft.branchIdsText),
      customerGroups: this.csv(draft.customerGroupsText), creatorIds: this.csv(draft.creatorIdsText),
    };
    this.saving.set(true); this.error.set('');
    const id = this.editingId();
    (id ? this.http.put(`${this.baseUrl}/${id}`, body) : this.http.post(this.baseUrl, body)).subscribe({
      next: () => { this.saving.set(false); this.dialogOpen.set(false); this.loadLists(); },
      error: error => { this.saving.set(false); this.error.set(this.messageOf(error, 'Không lưu được bảng giá.')); },
    });
  }

  addAllProducts(): void {
    const id = this.selectedCustomLists()[0]?.id; if (!id) return;
    if (!confirm('Thêm/cập nhật toàn bộ hàng hóa theo công thức bảng giá này?')) return;
    this.http.post<{ updated: number }>(`${this.baseUrl}/${id}/products/all`, {}).subscribe({
      next: result => { this.error.set(`Đã cập nhật ${result.updated} hàng hóa.`); this.loadLists(); this.setSelected(this.selectedIds()); },
      error: error => this.error.set(this.messageOf(error, 'Không cập nhật được giá hàng loạt.')),
    });
  }

  exportCsv(): void {
    const list = this.selectedCustomLists()[0];
    if (!list) return;
    const lines = [['Sku', 'ProductName', 'Price'], ...this.filteredRows().map(row => [row.sku, row.name, String(row.prices?.[list.id] ?? '')])]
      .map(values => values.map(value => `"${String(value).replaceAll('"', '""')}"`).join(','));
    const blob = new Blob([`\uFEFF${lines.join('\r\n')}`], { type: 'text/csv;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const anchor = document.createElement('a'); anchor.href = url;
    anchor.download = `${list.name.replace(/[^\p{L}\p{N}-]+/gu, '-')}.csv`; anchor.click(); URL.revokeObjectURL(url);
  }

  importCsv(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0]; const listId = this.selectedCustomLists()[0]?.id;
    if (!file || !listId) return;
    file.text().then(text => {
      const rows = text.replace(/^\uFEFF/, '').split(/\r?\n/).filter(line => line.trim()).slice(1)
        .map(line => this.parseCsvLine(line)).filter(values => values.length >= 2)
        .map(values => ({ sku: values[0].trim(), price: values.at(-1)?.trim() ? Number(values.at(-1)!.replace(/[,.\s]/g, '')) : Number.NaN }));
      if (!rows.length || rows.some(row => !row.sku || !Number.isFinite(row.price) || row.price < 0)) {
        this.error.set('CSV cần có tiêu đề và các cột Mã hàng, Tên hàng, Giá; giá phải là số không âm.'); return;
      }
      this.http.post<{ updated: number }>(`${this.baseUrl}/${listId}/items/import`, { items: rows }).subscribe({
        next: result => { this.error.set(`Đã nhập ${result.updated} dòng giá.`); this.setSelected(this.selectedIds()); this.loadLists(); },
        error: error => this.error.set(this.messageOf(error, 'Không nhập được tệp giá.')),
      });
    }).catch(() => this.error.set('Không đọc được tệp CSV.'));
    input.value = '';
  }

  updatePrice(row: PriceRow, listId: string, value: string): void {
    const price = Number(value.replace(/[,.\s]/g, ''));
    if (!Number.isFinite(price) || price < 0) return;
    this.http.put(`${this.baseUrl}/${listId}/items/${row.id}`, { price }).subscribe({
      next: () => { row.prices![listId] = price; this.rows.update(current => [...current]); },
      error: error => this.error.set(this.messageOf(error, 'Không cập nhật được giá.')),
    });
  }

  deleteList(list: PriceList): void {
    if (!confirm(`Xóa bảng giá “${list.name}” và các mức giá trong bảng?`)) return;
    this.http.delete(`${this.baseUrl}/${list.id}`).subscribe({
      next: () => { this.selectedIds.update(ids => ids.filter(id => id !== list.id)); this.loadLists(); },
      error: error => this.error.set(this.messageOf(error, 'Không xóa được bảng giá.')),
    });
  }

  setDraft(field: keyof PriceListDraft, value: unknown): void { this.draft.update(current => ({ ...current, [field]: value })); }
  format(value: number | null): string { return value == null ? '—' : value.toLocaleString('en-US', { maximumFractionDigits: 2 }); }
  private csv(text: string): string[] { return text.split(',').map(value => value.trim()).filter(Boolean); }
  private parseCsvLine(line: string): string[] {
    const values: string[] = []; let value = ''; let quoted = false;
    for (let i = 0; i < line.length; i++) {
      const char = line[i];
      if (char === '"' && quoted && line[i + 1] === '"') { value += '"'; i++; }
      else if (char === '"') quoted = !quoted;
      else if (char === ',' && !quoted) { values.push(value); value = ''; }
      else value += char;
    }
    values.push(value); return values;
  }
  private messageOf(error: any, fallback: string): string { return error?.error?.message ?? fallback; }
}
