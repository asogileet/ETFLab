const baseHeaders = {
  "Content-Type": "application/json"
};

function authHeaders() {
  const token = localStorage.getItem("token");
  return token ? { Authorization: `Bearer ${token}` } : {};
}

export async function login(username, password) {
  const res = await fetch("/api/auth/login", {
    method: "POST",
    headers: baseHeaders,
    body: JSON.stringify({ username, password })
  });

  if (!res.ok) {
    throw new Error("帳號或密碼錯誤");
  }

  return res.json();
}

export async function runBacktest(payload) {
  const res = await fetch("/api/backtest", {
    method: "POST",
    headers: { ...baseHeaders, ...authHeaders() },
    body: JSON.stringify(payload)
  });

  if (!res.ok) {
    throw new Error("回測失敗");
  }

  return res.json();
}

export async function listRuns() {
  const res = await fetch("/api/backtest/runs", {
    method: "GET",
    headers: { ...baseHeaders, ...authHeaders() }
  });

  if (!res.ok) {
    throw new Error("讀取回測紀錄失敗");
  }

  return res.json();
}

export async function getHistory(symbol, start, end) {
  const params = new URLSearchParams({ start, end });
  const res = await fetch(`/api/market/history/${encodeURIComponent(symbol)}?${params.toString()}`, {
    method: "GET",
    headers: { ...baseHeaders, ...authHeaders() }
  });

  if (!res.ok) {
    throw new Error("讀取歷史行情失敗");
  }

  return res.json();
}
