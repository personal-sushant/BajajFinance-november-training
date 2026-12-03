namespace InternalSell {
    export function calculateSalesNetProfit(
        costOfGoodsSold: number,
        expenses: number,
        actualSales: number
    ): number {
        const netProfit = actualSales - costOfGoodsSold - expenses;
        console.log(`Internal Sell - Net Profit (without GST):${'\u20B9'} ${netProfit}`);
        return netProfit;
    }
}

namespace ExternalSales {
    const GST_RATE = 0.18; // 18% GST

    export function calculateSalesNetProfit(
        costOfGoodsSold: number,
        expenses: number,
        actualSales: number
    ): number {
        const gstAmount = actualSales * GST_RATE;
        const netProfit = actualSales - costOfGoodsSold - expenses - gstAmount;
        console.log(`External Sales - Net Profit (with GST): \u20B9 ${netProfit}`);
        return netProfit;
    }
}
 
const costOfGoodsSold = 1000; // COGS
const expenses = 200; // Additional expenses
const actualSales = 2000; // Actual sales revenue

// Internal Sell Calculation
InternalSell.calculateSalesNetProfit(costOfGoodsSold, expenses, actualSales);

// External Sales Calculation
ExternalSales.calculateSalesNetProfit(costOfGoodsSold, expenses, actualSales);