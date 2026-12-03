"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var InternalSell;
(function (InternalSell) {
    function calculateSalesNetProfit(costOfGoodsSold, expenses, actualSales) {
        const netProfit = actualSales - costOfGoodsSold - expenses;
        console.log(`Internal Sell - Net Profit (without GST):${'\u20B9'} ${netProfit}`);
        return netProfit;
    }
    InternalSell.calculateSalesNetProfit = calculateSalesNetProfit;
})(InternalSell || (InternalSell = {}));
var ExternalSales;
(function (ExternalSales) {
    const GST_RATE = 0.18; // 18% GST
    function calculateSalesNetProfit(costOfGoodsSold, expenses, actualSales) {
        const gstAmount = actualSales * GST_RATE;
        const netProfit = actualSales - costOfGoodsSold - expenses - gstAmount;
        console.log(`External Sales - Net Profit (with GST): \u20B9 ${netProfit}`);
        return netProfit;
    }
    ExternalSales.calculateSalesNetProfit = calculateSalesNetProfit;
})(ExternalSales || (ExternalSales = {}));
const costOfGoodsSold = 1000; // COGS
const expenses = 200; // Additional expenses
const actualSales = 2000; // Actual sales revenue
// Internal Sell Calculation
InternalSell.calculateSalesNetProfit(costOfGoodsSold, expenses, actualSales);
// External Sales Calculation
ExternalSales.calculateSalesNetProfit(costOfGoodsSold, expenses, actualSales);
//# sourceMappingURL=sales_net_profit.js.map