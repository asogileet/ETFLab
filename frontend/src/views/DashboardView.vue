<template>
  <main class="page dashboard-page">
    <header class="topbar card">
      <div>
        <h1>ETF 回測 Dashboard</h1>
        <p>比較任兩檔 ETF 真實歷史資料，觀察報酬、回撤與波動差異</p>
      </div>
      <button class="ghost" @click="logout">Logout</button>
    </header>

    <section class="card controls">
      <label>
        <span>商品代碼 A</span>
        <input v-model="symbolA" placeholder="例如 0050.TW" />
      </label>

      <label>
        <span>商品代碼 B</span>
        <input v-model="symbolB" placeholder="例如 00631L.TW" />
      </label>

      <label>
        <span>策略</span>
        <select v-model="strategy">
          <option value="none">無策略</option>
          <option value="dca">定期定額 DCA</option>
          <option value="ma">均線策略 MA</option>
        </select>
      </label>

      <label>
        <span>起始日期</span>
        <input v-model="startDate" type="date" />
      </label>

      <label>
        <span>結束日期</span>
        <input v-model="endDate" type="date" />
      </label>

      <label>
        <span>回測名稱</span>
        <input v-model="runName" placeholder="2026 Q1 測試" />
      </label>

      <button :disabled="loading" @click="run">{{ loading ? "Running..." : "Run" }}</button>
    </section>

    <section class="card" v-if="historyCount">
      <strong>資料來源</strong>
      <p>Yahoo Finance / {{ normalizedSymbolA }} ({{ currencySymbolA }}) 與 {{ normalizedSymbolB }} ({{ currencySymbolB }})，共同交易日 {{ historyCount }} 筆，區間 {{ startDate }} 到 {{ endDate }}</p>
    </section>

    <section class="card" v-if="chartData.labels.length">
      <div class="chart-toolbar">
        <strong>圖表模式</strong>
        <select v-model="chartMode" class="chart-mode-select">
          <option value="normalized">基準化走勢（起點 = 100）</option>
          <option value="raw">原始股價（收盤價）</option>
        </select>
      </div>
      <div class="chart-frame">
        <Line :data="chartData" :options="chartOptions" />
      </div>
    </section>

    <section class="card metrics" v-if="summary">
      <article>
        <h3>{{ normalizedSymbolA }} 累積報酬</h3>
        <p>{{ formatPct(summary.cumulativeReturn0050) }}</p>
      </article>
      <article>
        <h3>{{ normalizedSymbolB }} 累積報酬</h3>
        <p>{{ formatPct(summary.cumulativeReturn2x) }}</p>
      </article>
      <article>
        <h3>{{ normalizedSymbolA }} 最大回撤</h3>
        <p>{{ formatPct(summary.maxDrawdown0050) }}</p>
      </article>
      <article>
        <h3>{{ normalizedSymbolB }} 最大回撤</h3>
        <p>{{ formatPct(summary.maxDrawdown2x) }}</p>
      </article>
      <article>
        <h3>{{ normalizedSymbolA }} 波動</h3>
        <p>{{ formatPct(summary.volatility0050) }}</p>
      </article>
      <article>
        <h3>{{ normalizedSymbolB }} 波動</h3>
        <p>{{ formatPct(summary.volatility2x) }}</p>
      </article>
    </section>

    <section class="card">
      <h2>回測紀錄</h2>
      <ul class="runs">
        <li v-for="r in runs" :key="r.id">
          {{ r.name }} - {{ r.symbolA }} vs {{ r.symbolB }} - {{ r.startDate?.slice(0, 10) }} ~ {{ r.endDate?.slice(0, 10) }} - {{ fmtDate(r.createdAt) }}
        </li>
      </ul>
    </section>

    <p v-if="error" class="error">{{ error }}</p>
  </main>
</template>

<script setup>
import {
  Chart as ChartJS,
  LineElement,
  CategoryScale,
  LinearScale,
  PointElement,
  Tooltip,
  Legend
} from "chart.js";
import { Line } from "vue-chartjs";
import { onMounted, ref, watch } from "vue";
import { useRouter } from "vue-router";
import { getHistory, listRuns, runBacktest } from "../api/etf";

ChartJS.register(LineElement, CategoryScale, LinearScale, PointElement, Tooltip, Legend);

const router = useRouter();
const loading = ref(false);
const error = ref("");
const strategy = ref("none");
const symbolA = ref("0050.TW");
const symbolB = ref("00631L.TW");
const runName = ref("雙 ETF 比較");
const summary = ref(null);
const runs = ref([]);
const historyCount = ref(0);
const startDate = ref("2024-01-01");
const endDate = ref(new Date().toISOString().slice(0, 10));
const currencySymbolA = ref("TWD");
const currencySymbolB = ref("TWD");
const chartMode = ref("normalized");

const normalizedSymbolA = ref("0050.TW");
const normalizedSymbolB = ref("00631L.TW");

const normalizedChartData = ref({
  labels: [],
  datasets: []
});

const rawChartData = ref({
  labels: [],
  datasets: []
});

const chartData = ref({
  labels: [],
  datasets: []
});

const chartOptions = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: { position: "bottom" }
  }
};

function formatPct(v) {
  return `${(Number(v) * 100).toFixed(2)}%`;
}

function fmtDate(v) {
  return new Date(v).toLocaleString();
}

function applyChartMode() {
  chartData.value = chartMode.value === "raw" ? rawChartData.value : normalizedChartData.value;
}

async function run() {
  loading.value = true;
  error.value = "";

  try {
    normalizedSymbolA.value = symbolA.value.trim().toUpperCase();
    normalizedSymbolB.value = symbolB.value.trim().toUpperCase();

    if (!normalizedSymbolA.value || !normalizedSymbolB.value) {
      throw new Error("請輸入兩檔 ETF 商品代碼");
    }

    const historyA = await getHistory(normalizedSymbolA.value, startDate.value, endDate.value);
    const historyB = await getHistory(normalizedSymbolB.value, startDate.value, endDate.value);

    if (historyA.currency) {
      currencySymbolA.value = historyA.currency === "TWD" ? "NT$" : historyA.currency;
    }

    if (historyB.currency) {
      currencySymbolB.value = historyB.currency === "TWD" ? "NT$" : historyB.currency;
    }

    if (!historyA.prices || historyA.prices.length < 2) {
      throw new Error(`${normalizedSymbolA.value} 歷史資料不足，無法回測`);
    }

    if (!historyB.prices || historyB.prices.length < 2) {
      throw new Error(`${normalizedSymbolB.value} 歷史資料不足，無法回測`);
    }

    const seriesA = new Map(historyA.prices.map((x) => [x.date.slice(0, 10), Number(x.close)]));
    const seriesB = new Map(historyB.prices.map((x) => [x.date.slice(0, 10), Number(x.close)]));
    const alignedDates = [...seriesA.keys()].filter((d) => seriesB.has(d)).sort();

    historyCount.value = alignedDates.length;

    if (historyCount.value < 2) {
      throw new Error("歷史資料不足，無法回測");
    }

    rawChartData.value = {
      labels: alignedDates,
      datasets: [
        {
          label: normalizedSymbolA.value,
          data: alignedDates.map((d) => seriesA.get(d)),
          borderColor: "#1f7a8c",
          backgroundColor: "#1f7a8c33",
          tension: 0.3
        },
        {
          label: normalizedSymbolB.value,
          data: alignedDates.map((d) => seriesB.get(d)),
          borderColor: "#bf4342",
          backgroundColor: "#bf434233",
          tension: 0.3
        }
      ]
    };

    const res = await runBacktest({
      name: `${runName.value} (${startDate.value} ~ ${endDate.value})`,
      strategy: strategy.value,
      symbolA: normalizedSymbolA.value,
      symbolB: normalizedSymbolB.value,
      startDate: startDate.value,
      endDate: endDate.value,
      prices: historyA.prices,
      prices2x: historyB.prices
    });

    summary.value = res.summary;

    normalizedChartData.value = {
      labels: res.results.map((x) => x.date.slice(0, 10)),
      datasets: [
        {
          label: normalizedSymbolA.value,
          data: res.results.map((x) => x.price0050),
          borderColor: "#1f7a8c",
          backgroundColor: "#1f7a8c33",
          tension: 0.3
        },
        {
          label: normalizedSymbolB.value,
          data: res.results.map((x) => x.price2x),
          borderColor: "#bf4342",
          backgroundColor: "#bf434233",
          tension: 0.3
        }
      ]
    };

    applyChartMode();

    await refreshRuns();
  } catch (e) {
    error.value = e.message;
  } finally {
    loading.value = false;
  }
}

async function refreshRuns() {
  try {
    runs.value = await listRuns();
  } catch {
    runs.value = [];
  }
}

function logout() {
  localStorage.removeItem("token");
  localStorage.removeItem("userId");
  router.push("/login");
}

onMounted(async () => {
  await refreshRuns();
  await run();
});

watch(chartMode, applyChartMode);
</script>
