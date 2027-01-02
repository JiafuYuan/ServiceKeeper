var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e) {
        reject(e);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e) {
        reject(e);
      }
    };
    var step = (x2) => x2.done ? resolve(x2.value) : Promise.resolve(x2.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { aR as o, __tla as __tla_0 } from "./index-BB8OL6Yx.js";
let f, y, U, m, C, S, p, x, d, D, k, h;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  const u = [
    "Succeeded",
    "Failed",
    "RolledBack"
  ];
  d = function(e) {
    return !!(e && u.includes(e));
  };
  function c(e, t, n) {
    return e !== "WebDirectory" || t && t !== "None" ? true : !!(n == null ? void 0 : n.some((i) => (i.stage || "").toLowerCase() === "healthchecking"));
  }
  p = function(e, t = "Upgrade", n, i) {
    const r = e === "WebDirectory", a = c(e, n, i);
    if (t === "Rollback") {
      if (r) {
        const s = [
          {
            key: "Pending",
            title: "\u6821\u9A8C\u5907\u4EFD"
          },
          {
            key: "Deploying",
            title: "\u8FD8\u539F\u6587\u4EF6"
          }
        ];
        return a && s.push({
          key: "HealthChecking",
          title: "\u5065\u5EB7\u89C2\u5BDF"
        }), s;
      }
      return [
        {
          key: "Pending",
          title: "\u6821\u9A8C\u5907\u4EFD"
        },
        {
          key: "Stopping",
          title: "\u505C\u6B62\u670D\u52A1"
        },
        {
          key: "Deploying",
          title: "\u8FD8\u539F\u6587\u4EF6"
        },
        {
          key: "Starting",
          title: "\u542F\u52A8\u670D\u52A1"
        },
        {
          key: "HealthChecking",
          title: "\u5065\u5EB7\u89C2\u5BDF"
        }
      ];
    }
    if (r) {
      const s = [
        {
          key: "Pending",
          title: "\u51C6\u5907\u6821\u9A8C"
        },
        {
          key: "BackingUp",
          title: "\u65E5\u671F\u5907\u4EFD"
        },
        {
          key: "Deploying",
          title: "\u76EE\u5F55\u90E8\u7F72"
        }
      ];
      return a && s.push({
        key: "HealthChecking",
        title: "\u5065\u5EB7\u89C2\u5BDF"
      }), s;
    }
    return [
      {
        key: "Pending",
        title: "\u51C6\u5907\u6821\u9A8C"
      },
      {
        key: "Stopping",
        title: "\u505C\u6B62\u670D\u52A1"
      },
      {
        key: "BackingUp",
        title: "\u65E5\u671F\u5907\u4EFD"
      },
      {
        key: "Deploying",
        title: "\u76EE\u5F55\u90E8\u7F72"
      },
      {
        key: "Starting",
        title: "\u542F\u52A8\u670D\u52A1"
      },
      {
        key: "HealthChecking",
        title: "\u5065\u5EB7\u89C2\u5BDF"
      }
    ];
  };
  f = function(e, t, n) {
    return e !== "WebDirectory" ? "" : c(e, t, n) ? "\u76EE\u5F55\u53D1\u5E03\u6A21\u5F0F\uFF1A\u5DF2\u8DF3\u8FC7\u505C\u670D / \u542F\u670D\uFF08\u5DF2\u542F\u7528\u5E94\u7528\u7EA7\u5065\u5EB7\u68C0\u67E5\uFF09" : "\u76EE\u5F55\u53D1\u5E03\u6A21\u5F0F\uFF1A\u5DF2\u8DF3\u8FC7\u505C\u670D / \u542F\u670D / \u5065\u5EB7\u89C2\u5BDF";
  };
  k = function(e, t) {
    if (!e || t.length === 0) return 0;
    if (e.status === "Succeeded") return t.length;
    const n = t.findIndex((r) => r.key === e.status);
    if (n >= 0) return n;
    if (e.status === "Failed" || e.status === "RolledBack") {
      const r = [
        ...e.steps || []
      ].reverse().find((a) => a.isCompleted !== false && !a.isSuccess);
      if (r) {
        const a = t.findIndex((s) => s.key.toLowerCase() === (r.stage || "").toLowerCase());
        if (a >= 0) return a;
      }
    }
    let i = 0;
    for (const r of e.steps || []) {
      const a = (r.stage || "").toLowerCase(), s = t.findIndex((l) => l.key.toLowerCase() === a);
      s > i && (i = s);
    }
    return i;
  };
  y = function(e) {
    return e ? e === "Succeeded" ? "finish" : e === "Failed" || e === "RolledBack" ? "error" : "process" : "process";
  };
  h = (e, t, n) => {
    const i = new FormData();
    return i.append("file", t), o.request("post", `/service-upgrade/${e}/upload-package`, {
      data: i,
      timeout: 6e5,
      onUploadProgress: (r) => {
        n && r.total && r.total > 0 && n(Math.min(100, Math.round(r.loaded * 100 / r.total)));
      }
    }, {
      headers: {
        "Content-Type": "multipart/form-data"
      }
    });
  };
  S = (e) => o.request("get", `/service-upgrade/${e}/backups`);
  U = (e) => o.request("get", "/service-upgrade/logs", {
    params: e
  });
  m = (e) => o.request("get", `/service-upgrade/logs/${e}`);
  D = (e, t) => o.request("post", `/service-upgrade/${e}/execute-async`, {
    data: t
  });
  x = (e, t) => o.request("post", `/service-upgrade/${e}/rollback-async`, {
    data: t
  });
  C = (e) => o.request("get", `/service-upgrade/logs/${e}/progress`);
}));
export {
  __tla,
  f as a,
  y as b,
  U as c,
  m as d,
  C as e,
  S as f,
  p as g,
  x as h,
  d as i,
  D as j,
  k as r,
  h as u
};
