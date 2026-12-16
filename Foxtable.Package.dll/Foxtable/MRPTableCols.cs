using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200008F RID: 143
	[ComVisible(true)]
	[o_00__("3388")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MRPTableCols
	{
		// Token: 0x0600053D RID: 1341 RVA: 0x0001CFBC File Offset: 0x0001B1BC
		public MRPTableCols()
		{
			this.MaterialCol = "物料";
			this.StockCol = "库存数量";
			this.MinimumCol = "最低库存";
			this.QuantityCol = "计划_需求数量";
			this.FromStockCol = "计划_来自库存";
			this.PurchaseCol = "计划_需要采购";
			this.PurchasePriceCol = "计划_采购单价";
			this.PurchaseCostCol = "计划_采购成本";
			this.ProductionCol = "计划_需要生产";
			this.SCPriceCol = "计划_加工单价";
			this.SCCostCol = "计划_加工成本";
			this.ReplenishCol = "计划_补充库存";
			this.RemainingCol = "剩余库存";
			this.AssembleCol = "计划_用于生产";
			this.MaintenanceCol = "计划_用于售后";
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0001D074 File Offset: 0x0001B274
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x0001D07C File Offset: 0x0001B27C
		public string MaterialCol { get; set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0001D085 File Offset: 0x0001B285
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x0001D08D File Offset: 0x0001B28D
		public string StockCol { get; set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0001D096 File Offset: 0x0001B296
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x0001D09E File Offset: 0x0001B29E
		public string MinimumCol { get; set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0001D0A7 File Offset: 0x0001B2A7
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x0001D0AF File Offset: 0x0001B2AF
		public string QuantityCol { get; set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0001D0B8 File Offset: 0x0001B2B8
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x0001D0C0 File Offset: 0x0001B2C0
		public string FromStockCol { get; set; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0001D0C9 File Offset: 0x0001B2C9
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x0001D0D1 File Offset: 0x0001B2D1
		public string PurchaseCol { get; set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0001D0DA File Offset: 0x0001B2DA
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x0001D0E2 File Offset: 0x0001B2E2
		public string PurchasePriceCol { get; set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0001D0EB File Offset: 0x0001B2EB
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x0001D0F3 File Offset: 0x0001B2F3
		public string PurchaseCostCol { get; set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0001D0FC File Offset: 0x0001B2FC
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x0001D104 File Offset: 0x0001B304
		public string ProductionCol { get; set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0001D10D File Offset: 0x0001B30D
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x0001D115 File Offset: 0x0001B315
		public string SCPriceCol { get; set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0001D11E File Offset: 0x0001B31E
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x0001D126 File Offset: 0x0001B326
		public string SCCostCol { get; set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0001D12F File Offset: 0x0001B32F
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x0001D137 File Offset: 0x0001B337
		public string ReplenishCol { get; set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0001D140 File Offset: 0x0001B340
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x0001D148 File Offset: 0x0001B348
		public string RemainingCol { get; set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0001D151 File Offset: 0x0001B351
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x0001D159 File Offset: 0x0001B359
		public string AssembleCol { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0001D162 File Offset: 0x0001B362
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0001D16A File Offset: 0x0001B36A
		public string MaintenanceCol { get; set; }

		// Token: 0x04000128 RID: 296
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000129 RID: 297
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400012A RID: 298
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400012B RID: 299
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400012C RID: 300
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400012D RID: 301
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400012E RID: 302
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400012F RID: 303
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000130 RID: 304
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000131 RID: 305
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000132 RID: 306
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000133 RID: 307
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000134 RID: 308
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000135 RID: 309
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000136 RID: 310
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;
	}
}
