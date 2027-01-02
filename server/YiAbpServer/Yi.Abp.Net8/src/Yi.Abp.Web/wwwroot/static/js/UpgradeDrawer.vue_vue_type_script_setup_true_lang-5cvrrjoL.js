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
import { d as Ve, v as x, q as g, J as $e, L as Be, aO as Fe, r as c, o as i, h as _, i as n, c as v, b as o, f as l, U as d, g as r, V as p, Q as R, R as j, aA as V, aP as Re, __tla as __tla_0 } from "./index-D2_i-WLu.js";
import { _ as Ue, __tla as __tla_1 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-BtpubctL.js";
import { m as Le, __tla as __tla_2 } from "./service-CBSR1eQB.js";
import { g as Me, a as Ne, r as De, b as Ie, u as Ae, j as Ee, e as je, __tla as __tla_3 } from "./upgrade-CRYYGMbR.js";
let At;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_3;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let Oe, We, He, qe, Ze, Ge, Je, Ke, Qe, Xe, Ye, et, tt, lt, at, st, it, nt, ot, rt, ut, dt, ct, vt, pt, mt, ft, _t, gt, yt, bt, xt, ht, kt, wt, St, Pt, Ct, Tt, zt, Vt, $t, Bt, Ft, Rt, Ut, Lt;
  Oe = {
    key: 0,
    class: "flex flex-col gap-4"
  };
  We = {
    class: "font-mono font-medium"
  };
  He = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3"
  };
  qe = {
    class: "flex items-center justify-between gap-2 mb-2"
  };
  Ze = l("div", {
    class: "text-xs font-medium text-gray-600 dark:text-gray-300"
  }, [
    r(" \u5F53\u524D\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355\uFF08\u4E0D\u8986\u76D6\u3001\u4E0D\u5220\u9664\u7EBF\u4E0A\u72EC\u6709\u6587\u4EF6\u5982 "),
    l("code", null, ".pfx"),
    r("\uFF0C\u65B0\u5305\u540C\u540D\u6587\u4EF6\u53E6\u5B58\u4E3A "),
    l("code", null, ".new"),
    r("\uFF09 ")
  ], -1);
  Ge = {
    class: "flex flex-wrap gap-1.5"
  };
  Je = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  Ke = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  Qe = l("div", {
    class: "text-sm font-medium"
  }, "1. \u4E0A\u4F20 .zip \u5347\u7EA7\u5305\u5E76\u6267\u884C\u5B89\u5168\u9884\u68C0", -1);
  Xe = l("div", {
    class: "py-2"
  }, [
    l("div", {
      class: "text-sm text-gray-600 dark:text-gray-300"
    }, [
      r(" \u5C06 "),
      l("strong", null, ".zip"),
      r(" \u5347\u7EA7\u5305\u62D6\u62FD\u5230\u6B64\u5904\uFF0C\u6216 "),
      l("span", {
        class: "text-blue-500"
      }, "\u70B9\u51FB\u9009\u62E9\u6587\u4EF6")
    ]),
    l("div", {
      class: "text-xs text-gray-400 mt-1"
    }, " \u670D\u52A1\u7AEF\u5B9E\u65F6\u6267\u884C ZipSlip / ZipBomb / \u7B26\u53F7\u94FE\u63A5 / \u5927\u5C0F\u5199\u51B2\u7A81\u5B89\u5168\u9884\u68C0\u5E76\u8BA1\u7B97 SHA256 ")
  ], -1);
  Ye = {
    key: 2,
    class: "bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-800 rounded p-3 text-xs flex flex-col gap-1.5"
  };
  et = {
    class: "flex items-center justify-between gap-2"
  };
  tt = {
    class: "font-medium text-green-700 dark:text-green-300"
  };
  lt = {
    class: "text-gray-600 dark:text-gray-300 break-all"
  };
  at = {
    class: "font-mono"
  };
  st = {
    class: "flex flex-wrap items-center gap-1 mt-0.5"
  };
  it = l("span", {
    class: "text-gray-500"
  }, "\u9876\u5C42\u6761\u76EE\u9884\u89C8\uFF1A", -1);
  nt = {
    key: 0,
    class: "text-gray-400"
  };
  ot = {
    key: 0,
    class: "text-amber-600 dark:text-amber-400 mt-0.5"
  };
  rt = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  ut = l("div", {
    class: "text-sm font-medium"
  }, "2. \u914D\u7F6E\u5347\u7EA7\u53C2\u6570", -1);
  dt = {
    class: "text-xs text-gray-400 mt-1 w-full"
  };
  ct = l("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u4EC5\u5F53\u5305\u5185\u5168\u90E8\u5185\u5BB9\u4F4D\u4E8E\u552F\u4E00\u9876\u5C42\u6587\u4EF6\u5939\u4E0B\u65F6\u5265\u79BB\u8BE5\u5C42 ", -1);
  vt = l("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u542F\u52A8\u5931\u8D25\u6216\u5065\u5EB7\u89C2\u5BDF\u671F\u5D29\u6E83\u65F6\u81EA\u52A8\u4F7F\u7528\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u6062\u590D ", -1);
  pt = {
    class: "flex items-center justify-between gap-2"
  };
  mt = {
    key: 0,
    class: "text-xs text-blue-500"
  };
  ft = {
    key: 1
  };
  _t = {
    key: 0,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  gt = {
    class: "flex flex-wrap items-center justify-between gap-2"
  };
  yt = {
    class: "flex flex-wrap items-center gap-2"
  };
  bt = l("div", {
    class: "text-sm font-medium"
  }, "3. \u5B9E\u65F6\u6267\u884C\u8FDB\u5EA6\u4E0E\u7ED3\u679C", -1);
  xt = {
    class: "flex flex-wrap items-center gap-2"
  };
  ht = {
    class: "text-xs text-gray-500"
  };
  kt = {
    key: 1,
    class: "flex items-center justify-between gap-2 px-3 py-2 rounded bg-amber-50 dark:bg-amber-900/20 border border-amber-200 dark:border-amber-800 text-xs"
  };
  wt = l("span", {
    class: "text-amber-700 dark:text-amber-300"
  }, [
    r(" \u68C0\u6D4B\u5230\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\u5DF2\u53E6\u5B58\u65B0\u7248\u53C2\u8003\uFF08"),
    l("code", null, ".new"),
    r("\uFF09\uFF0C\u5EFA\u8BAE\u5BF9\u6BD4\u5E76\u6309\u9700\u5408\u5E76\u65B0\u914D\u7F6E\u9879\u3002 ")
  ], -1);
  St = {
    key: 2,
    class: "text-xs text-gray-500 break-all"
  };
  Pt = {
    class: "font-mono"
  };
  Ct = l("div", {
    class: "text-xs font-medium text-gray-500 mb-2"
  }, "\u9636\u6BB5\u6B65\u9AA4\u65F6\u95F4\u8F74", -1);
  Tt = {
    class: "text-xs font-medium"
  };
  zt = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  Vt = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  $t = {
    key: 3
  };
  Bt = {
    class: "text-xs font-medium text-gray-500 mb-2"
  };
  Ft = {
    key: 0,
    class: "flex items-center justify-between gap-2"
  };
  Rt = {
    class: "font-mono text-xs truncate"
  };
  Ut = {
    key: 1,
    class: "text-gray-400"
  };
  Lt = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  At = Ve({
    __name: "UpgradeDrawer",
    props: {
      visible: {
        type: Boolean
      },
      service: {}
    },
    emits: [
      "update:visible",
      "completed",
      "preserve-updated",
      "open-config-diff"
    ],
    setup(re, { emit: ue }) {
      const m = re, U = ue, K = x({
        get: () => m.visible,
        set: (e) => U("update:visible", e)
      }), O = g(false), W = g(false), $ = g([]), P = g(false), w = g(0), S = g(""), f = g(null), C = g(""), B = g(false), F = g(true), T = g(false), L = x(() => {
        var _a;
        return ((_a = m.service) == null ? void 0 : _a.deployMode) === "WebDirectory";
      }), M = g(false), h = g(""), Q = g(""), a = g(null), H = g(false);
      let N = null, D = false;
      const b = x(() => M.value || a.value !== null && !a.value.isTerminal), X = x(() => {
        var _a, _b, _c, _d;
        return (_d = (_c = (_a = a.value) == null ? void 0 : _a.deployMode) != null ? _c : (_b = m.service) == null ? void 0 : _b.deployMode) != null ? _d : "WindowsService";
      }), q = x(() => {
        var _a, _b;
        return Me(X.value, (_b = (_a = a.value) == null ? void 0 : _a.operationType) != null ? _b : "Upgrade");
      }), Y = x(() => Ne(X.value)), de = x(() => De(a.value, q.value)), ce = x(() => {
        var _a;
        return Ie((_a = a.value) == null ? void 0 : _a.status);
      }), ee = x(() => {
        var _a, _b;
        return ((_b = (((_a = a.value) == null ? void 0 : _a.skippedFiles) || []).find((u) => !!u.newFileRelativePath)) == null ? void 0 : _b.relativePath) || "";
      }), te = {
        Pending: {
          label: "\u51C6\u5907\u4E2D",
          type: "info"
        },
        Stopping: {
          label: "\u505C\u670D\u4E2D",
          type: "warning"
        },
        BackingUp: {
          label: "\u5907\u4EFD\u4E2D",
          type: "primary"
        },
        Deploying: {
          label: "\u90E8\u7F72\u4E2D",
          type: "primary"
        },
        Starting: {
          label: "\u542F\u52A8\u4E2D",
          type: "primary"
        },
        HealthChecking: {
          label: "\u5065\u5EB7\u68C0\u67E5\u4E2D",
          type: "primary"
        },
        Succeeded: {
          label: "\u5347\u7EA7\u6210\u529F",
          type: "success"
        },
        Failed: {
          label: "\u5347\u7EA7\u5931\u8D25",
          type: "danger"
        },
        RolledBack: {
          label: "\u5DF2\u81EA\u52A8\u56DE\u6EDA",
          type: "warning"
        }
      };
      function ve(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function Z(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function I(e, t) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || t;
      }
      function le(e) {
        return e === "PreservedAndSavedAsNew" ? {
          label: "\u4FDD\u7559\u73B0\u7F51\u5E76\u53E6\u5B58 .new",
          type: "warning"
        } : e === "PreservedSkipped" ? {
          label: "\u8DF3\u8FC7\u4FDD\u62A4\u73B0\u7F51",
          type: "info"
        } : e === "CreatedMissingPreserved" ? {
          label: "\u73B0\u7F51\u7F3A\u5931\u5DF2\u8865\u5EFA",
          type: "success"
        } : {
          label: e,
          type: "primary"
        };
      }
      function z() {
        N !== null && (clearInterval(N), N = null), H.value = false, D = false;
      }
      function ae(e) {
        return __async(this, null, function* () {
          if (!(D || !e)) {
            D = true;
            try {
              const u = (yield je(e)).data;
              a.value = u, u.isTerminal && (z(), u.status === "Succeeded" ? V(`\u670D\u52A1\u300C${u.serviceName}\u300D\u5347\u7EA7\u6210\u529F`, {
                type: "success"
              }) : u.status === "RolledBack" ? V("\u5347\u7EA7\u5065\u5EB7\u68C0\u67E5\u672A\u901A\u8FC7\uFF0C\u5DF2\u81EA\u52A8\u56DE\u6EDA\u5E76\u6062\u590D\u65E7\u7248\u672C\u8FD0\u884C", {
                type: "warning"
              }) : V(u.errorMessage || "\u5347\u7EA7\u6267\u884C\u5931\u8D25\uFF0C\u8BF7\u67E5\u770B\u6B65\u9AA4\u660E\u7EC6", {
                type: "error"
              }), U("completed", u));
            } catch (t) {
              h.value = I(t, "\u8F6E\u8BE2\u5347\u7EA7\u8FDB\u5EA6\u5931\u8D25");
            } finally {
              D = false;
            }
          }
        });
      }
      function pe(e) {
        z(), Q.value = e, H.value = true, ae(e), N = setInterval(() => {
          ae(e);
        }, 1e3);
      }
      function me() {
        var _a, _b, _c;
        z(), P.value = false, w.value = 0, S.value = "", f.value = null, C.value = "", B.value = false, F.value = (_b = (_a = m.service) == null ? void 0 : _a.autoRollbackOnFail) != null ? _b : true, T.value = false, M.value = false, h.value = "", Q.value = "", a.value = null, $.value = [
          ...((_c = m.service) == null ? void 0 : _c.preservePatterns) || []
        ];
      }
      function fe(e) {
        return __async(this, null, function* () {
          if (m.service) {
            W.value = true;
            try {
              const t = yield Le(m.service.id, e);
              $.value = t.data.preservePatterns || [], V("\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355\u5DF2\u66F4\u65B0\uFF0C\u672C\u6B21\u5347\u7EA7\u5C06\u7ACB\u5373\u751F\u6548", {
                type: "success"
              }), U("preserve-updated");
            } catch (t) {
              V(I(t, "\u66F4\u65B0\u4FDD\u7559\u767D\u540D\u5355\u5931\u8D25"), {
                type: "error"
              });
            } finally {
              W.value = false;
            }
          }
        });
      }
      function _e(e) {
        return __async(this, null, function* () {
          if (!m.service) return;
          const t = e.file;
          if (!t.name.toLowerCase().endsWith(".zip")) {
            S.value = "\u4EC5\u652F\u6301\u4E0A\u4F20 .zip \u683C\u5F0F\u7684\u5347\u7EA7\u5305\u6587\u4EF6\u3002";
            return;
          }
          P.value = true, w.value = 0, S.value = "", f.value = null, a.value = null, h.value = "";
          try {
            const u = yield Ae(m.service.id, t, (k) => {
              w.value = k;
            });
            f.value = u.data, w.value = 100, B.value = u.data.suggestedStripTopLevel, V("\u5347\u7EA7\u5305\u4E0A\u4F20\u4E0E\u5B89\u5168\u9884\u68C0\u901A\u8FC7", {
              type: "success"
            });
          } catch (u) {
            S.value = I(u, "\u5347\u7EA7\u5305\u4E0A\u4F20\u6216\u5B89\u5168\u9884\u68C0\u5931\u8D25"), f.value = null;
          } finally {
            P.value = false;
          }
        });
      }
      function ge() {
        return __async(this, null, function* () {
          var _a, _b;
          if (!m.service || !f.value) return;
          const e = C.value.trim() ? `\u76EE\u6807\u7248\u672C\uFF1A${C.value.trim()}\uFF0C` : "", t = T.value ? "\u3010\u589E\u91CF\u8986\u76D6\uFF1A\u4E0D\u5220\u9664\u8001\u76EE\u5F55\u5176\u4ED6\u6587\u4EF6\u3011" : "\u3010\u955C\u50CF\u66FF\u6362\uFF1A\u53D7\u767D\u540D\u5355\u4FDD\u62A4\u3011", u = L.value ? `\u5C06\u4F9D\u6B21\u6267\u884C\u65E5\u671F\u5907\u4EFD\u4E0E\u76EE\u5F55\u6587\u4EF6\u66FF\u6362${t}\uFF08\u7EAF\u76EE\u5F55\u53D1\u5E03\uFF0C\u8DF3\u8FC7\u505C\u670D/\u542F\u670D\uFF09\u3002` : `\u5C06\u4F9D\u6B21\u6267\u884C\u505C\u670D\u3001\u65E5\u671F\u5907\u4EFD\u3001\u76EE\u5F55\u6587\u4EF6\u90E8\u7F72${t}\u3001\u542F\u52A8\u4E0E\u5065\u5EB7\u89C2\u5BDF\u3002`, k = F.value ? "\u5931\u8D25\u65F6\u5C06\u81EA\u52A8\u56DE\u6EDA\u81F3\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u3002" : "\u5DF2\u5173\u95ED\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA\uFF0C\u8BF7\u6CE8\u610F\u98CE\u9669\u3002";
          try {
            yield Re.confirm(`\u786E\u5B9A\u5BF9\u300C${m.service.serviceName}\u300D\u6267\u884C\u5B89\u5168\u53D1\u5E03\u5417\uFF1F${e}${u}${k}`, "\u786E\u8BA4\u5F00\u59CB\u5B89\u5168\u53D1\u5E03", {
              confirmButtonText: "\u786E\u8BA4\u5F00\u59CB\u53D1\u5E03",
              cancelButtonText: "\u53D6\u6D88",
              type: "warning"
            });
          } catch (e2) {
            return;
          }
          M.value = true, h.value = "", a.value = null;
          try {
            const y = (yield Ee(m.service.id, {
              packageToken: f.value.packageToken,
              targetVersion: C.value.trim() || void 0,
              stripTopLevelDirectory: B.value,
              autoRollbackOnFail: F.value,
              incrementalOverlay: T.value
            })).data;
            a.value = {
              upgradeLogId: y.upgradeLogId,
              serviceId: y.serviceId,
              serviceName: y.serviceName,
              deployMode: (_a = m.service.deployMode) != null ? _a : "WindowsService",
              operationType: y.operationType,
              status: y.status,
              isTerminal: false,
              currentStageIndex: 0,
              totalStages: q.value.length,
              healthCheckSeconds: L.value ? 0 : (_b = m.service.healthCheckSeconds) != null ? _b : 15,
              healthCheckRemainingSeconds: null,
              autoRolledBack: false,
              durationMs: 0,
              startedAt: y.startedAt,
              steps: [],
              skippedFiles: []
            }, pe(y.upgradeLogId);
          } catch (A) {
            h.value = I(A, "\u63D0\u4EA4\u5F02\u6B65\u5347\u7EA7\u4EFB\u52A1\u5931\u8D25");
          } finally {
            M.value = false;
          }
        });
      }
      function se(e) {
        if (!m.service) return;
        const t = e || ee.value;
        t && U("open-config-diff", {
          serviceId: m.service.id,
          relativePath: t
        });
      }
      return $e(() => {
        var _a;
        return [
          m.visible,
          (_a = m.service) == null ? void 0 : _a.id
        ];
      }, ([e, t]) => {
        if (!e) {
          z();
          return;
        }
        e && t && me();
      }), Be(() => {
        z();
      }), Fe(() => {
        z();
      }), (e, t) => {
        var _a, _b;
        const u = c("el-tag"), k = c("el-descriptions-item"), A = c("el-descriptions"), y = c("el-button"), ye = c("el-upload"), be = c("el-progress"), G = c("el-alert"), xe = c("el-input"), E = c("el-form-item"), ie = c("el-radio-button"), he = c("el-radio-group"), ne = c("el-switch"), ke = c("el-form"), we = c("el-step"), Se = c("el-steps"), Pe = c("el-timeline-item"), Ce = c("el-timeline"), J = c("el-table-column"), Te = c("el-table"), ze = c("el-drawer");
        return i(), _(ze, {
          modelValue: K.value,
          "onUpdate:modelValue": t[9] || (t[9] = (s) => K.value = s),
          title: `\u5B89\u5168\u5347\u7EA7 \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "760px",
          "destroy-on-close": ""
        }, {
          default: n(() => {
            var _a2, _b2;
            return [
              e.service ? (i(), v("div", Oe, [
                o(A, {
                  column: 2,
                  border: "",
                  size: "small"
                }, {
                  default: n(() => [
                    o(k, {
                      label: "\u670D\u52A1/\u9879\u76EE\u540D"
                    }, {
                      default: n(() => [
                        l("span", We, d(e.service.serviceName), 1),
                        L.value ? (i(), _(u, {
                          key: 0,
                          size: "small",
                          type: "primary",
                          effect: "light",
                          class: "ml-2"
                        }, {
                          default: n(() => [
                            r(" Web / \u76EE\u5F55\u53D1\u5E03 ")
                          ]),
                          _: 1
                        })) : p("", true)
                      ]),
                      _: 1
                    }),
                    o(k, {
                      label: "\u5F53\u524D\u7248\u672C"
                    }, {
                      default: n(() => [
                        r(d(e.service.currentVersion || "-"), 1)
                      ]),
                      _: 1
                    }),
                    L.value ? p("", true) : (i(), v(R, {
                      key: 0
                    }, [
                      o(k, {
                        label: "\u505C\u670D\u8D85\u65F6"
                      }, {
                        default: n(() => {
                          var _a3;
                          return [
                            r(d((_a3 = e.service.stopTimeoutSeconds) != null ? _a3 : 30) + " \u79D2 ", 1)
                          ];
                        }),
                        _: 1
                      }),
                      o(k, {
                        label: "\u5065\u5EB7\u89C2\u5BDF\u7A97\u53E3"
                      }, {
                        default: n(() => {
                          var _a3;
                          return [
                            r(d((_a3 = e.service.healthCheckSeconds) != null ? _a3 : 15) + " \u79D2 ", 1)
                          ];
                        }),
                        _: 1
                      })
                    ], 64))
                  ]),
                  _: 1
                }),
                l("div", He, [
                  l("div", qe, [
                    Ze,
                    o(y, {
                      size: "small",
                      type: "primary",
                      plain: "",
                      loading: W.value,
                      disabled: b.value,
                      onClick: t[0] || (t[0] = (s) => O.value = true)
                    }, {
                      default: n(() => [
                        r(" \u4ECE\u8001\u76EE\u5F55\u9009\u62E9 ")
                      ]),
                      _: 1
                    }, 8, [
                      "loading",
                      "disabled"
                    ])
                  ]),
                  l("div", Ge, [
                    (i(true), v(R, null, j($.value, (s) => (i(), _(u, {
                      key: s,
                      size: "small",
                      type: "success",
                      effect: "light"
                    }, {
                      default: n(() => [
                        r(d(s), 1)
                      ]),
                      _: 2
                    }, 1024))), 128)),
                    $.value.length === 0 ? (i(), v("span", Je, " \u6682\u672A\u914D\u7F6E\u4FDD\u7559\u767D\u540D\u5355\uFF08\u70B9\u51FB\u53F3\u4FA7\u300C\u4ECE\u8001\u76EE\u5F55\u9009\u62E9\u300D\u52FE\u9009\u9700\u4FDD\u62A4\u7684\u76EE\u5F55\u4E0E\u6587\u4EF6\uFF09 ")) : p("", true)
                  ])
                ]),
                o(Ue, {
                  visible: O.value,
                  "onUpdate:visible": t[1] || (t[1] = (s) => O.value = s),
                  "service-id": e.service.id,
                  "model-value": $.value,
                  title: "\u4ECE\u8001\u7A0B\u5E8F\u76EE\u5F55\u9009\u62E9\u4E0D\u66FF\u6362 / \u4E0D\u5220\u9664\u7684\u76EE\u5F55\u548C\u6587\u4EF6",
                  onConfirm: fe
                }, null, 8, [
                  "visible",
                  "service-id",
                  "model-value"
                ]),
                l("div", Ke, [
                  Qe,
                  o(ye, {
                    drag: "",
                    action: "",
                    accept: ".zip",
                    "show-file-list": false,
                    disabled: P.value || b.value,
                    "http-request": _e
                  }, {
                    default: n(() => [
                      Xe
                    ]),
                    _: 1
                  }, 8, [
                    "disabled"
                  ]),
                  P.value || w.value > 0 && w.value < 100 ? (i(), _(be, {
                    key: 0,
                    percentage: w.value,
                    "stroke-width": 8
                  }, null, 8, [
                    "percentage"
                  ])) : p("", true),
                  S.value ? (i(), _(G, {
                    key: 1,
                    type: "error",
                    "show-icon": "",
                    title: S.value,
                    onClose: t[2] || (t[2] = (s) => S.value = "")
                  }, null, 8, [
                    "title"
                  ])) : p("", true),
                  f.value ? (i(), v("div", Ye, [
                    l("div", et, [
                      l("span", tt, " \u9884\u68C0\u901A\u8FC7\uFF1A" + d(f.value.fileName), 1),
                      o(u, {
                        size: "small",
                        type: "success"
                      }, {
                        default: n(() => [
                          r(d(ve(f.value.sizeBytes)) + " \xB7 " + d(f.value.entryCount) + " \u6761\u76EE ", 1)
                        ]),
                        _: 1
                      })
                    ]),
                    l("div", lt, [
                      r(" SHA256\uFF1A"),
                      l("code", at, d(f.value.sha256), 1)
                    ]),
                    l("div", st, [
                      it,
                      (i(true), v(R, null, j(f.value.topLevelEntries.slice(0, 12), (s) => (i(), _(u, {
                        key: s,
                        size: "small",
                        effect: "plain"
                      }, {
                        default: n(() => [
                          r(d(s), 1)
                        ]),
                        _: 2
                      }, 1024))), 128)),
                      f.value.topLevelEntries.length > 12 ? (i(), v("span", nt, " \u7B49\u5171 " + d(f.value.topLevelEntries.length) + " \u9879 ", 1)) : p("", true)
                    ]),
                    f.value.suggestedStripTopLevel ? (i(), v("div", ot, " \u63D0\u793A\uFF1A\u68C0\u6D4B\u5230\u538B\u7F29\u5305\u6240\u6709\u6587\u4EF6\u5305\u88F9\u5728\u5355\u4E00\u9876\u5C42\u76EE\u5F55\u300C" + d(f.value.topLevelEntries[0]) + "\u300D\u4E0B\uFF0C\u5DF2\u81EA\u52A8\u5EFA\u8BAE\u5F00\u542F\u9876\u5C42\u76EE\u5F55\u5265\u79BB\u3002 ", 1)) : p("", true)
                  ])) : p("", true)
                ]),
                l("div", rt, [
                  ut,
                  o(ke, {
                    "label-width": "140px",
                    size: "small"
                  }, {
                    default: n(() => [
                      o(E, {
                        label: "\u76EE\u6807\u7248\u672C\u53F7"
                      }, {
                        default: n(() => [
                          o(xe, {
                            modelValue: C.value,
                            "onUpdate:modelValue": t[3] || (t[3] = (s) => C.value = s),
                            placeholder: "\u4F8B\u5982 v2.1.0\uFF08\u53EF\u9009\uFF0C\u5347\u7EA7\u6210\u529F\u540E\u66F4\u65B0\u670D\u52A1\u5F53\u524D\u7248\u672C\uFF09",
                            maxlength: "64",
                            clearable: "",
                            disabled: b.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ])
                        ]),
                        _: 1
                      }),
                      o(E, {
                        label: "\u6587\u4EF6\u66FF\u6362\u65B9\u5F0F"
                      }, {
                        default: n(() => [
                          o(he, {
                            modelValue: T.value,
                            "onUpdate:modelValue": t[4] || (t[4] = (s) => T.value = s),
                            disabled: b.value
                          }, {
                            default: n(() => [
                              o(ie, {
                                value: false
                              }, {
                                default: n(() => [
                                  r("\u955C\u50CF\u66FF\u6362\uFF08\u63A8\u8350\uFF09")
                                ]),
                                _: 1
                              }),
                              o(ie, {
                                value: true
                              }, {
                                default: n(() => [
                                  r("\u4EC5\u589E\u91CF\u8986\u76D6")
                                ]),
                                _: 1
                              })
                            ]),
                            _: 1
                          }, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          l("div", dt, d(T.value ? "\u53EA\u8986\u76D6/\u65B0\u589E\u538B\u7F29\u5305\u5185\u7684\u6587\u4EF6\uFF0C\u7EDD\u4E0D\u5220\u9664\u8001\u76EE\u5F55\u4E2D\u7684\u5176\u4ED6\u6587\u4EF6\uFF08\u9002\u5408\u5C40\u90E8\u8865\u4E01/\u589E\u91CF\u66F4\u65B0\uFF09" : "\u6309\u65B0\u5305\u5B8C\u6574\u540C\u6B65\u76EE\u5F55\uFF0C\u6E05\u7406\u65E7\u6587\u4EF6\u4F46\u4E25\u683C\u4FDD\u62A4\u4E0A\u65B9\u4FDD\u7559\u767D\u540D\u5355\u4E2D\u7684\u76EE\u5F55\u4E0E\u6587\u4EF6"), 1)
                        ]),
                        _: 1
                      }),
                      o(E, {
                        label: "\u5265\u79BB\u5355\u5C42\u9876\u5C42\u76EE\u5F55"
                      }, {
                        default: n(() => [
                          o(ne, {
                            modelValue: B.value,
                            "onUpdate:modelValue": t[5] || (t[5] = (s) => B.value = s),
                            disabled: b.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          ct
                        ]),
                        _: 1
                      }),
                      o(E, {
                        label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA"
                      }, {
                        default: n(() => [
                          o(ne, {
                            modelValue: F.value,
                            "onUpdate:modelValue": t[6] || (t[6] = (s) => F.value = s),
                            disabled: b.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          vt
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  l("div", pt, [
                    H.value ? (i(), v("span", mt, " \u540E\u53F0\u4EFB\u52A1\u6267\u884C\u4E2D\uFF08\u6BCF\u79D2\u81EA\u52A8\u5237\u65B0\u8FDB\u5EA6\uFF0C\u5173\u95ED\u62BD\u5C49\u4E0D\u4F1A\u4E2D\u65AD\u5347\u7EA7\uFF09 ")) : (i(), v("span", ft)),
                    o(y, {
                      type: "primary",
                      loading: b.value,
                      disabled: !f.value || P.value || b.value,
                      onClick: ge
                    }, {
                      default: n(() => [
                        r(d(b.value ? "\u5347\u7EA7\u6267\u884C\u4E2D..." : "\u5F00\u59CB\u5B89\u5168\u5347\u7EA7"), 1)
                      ]),
                      _: 1
                    }, 8, [
                      "loading",
                      "disabled"
                    ])
                  ]),
                  h.value ? (i(), _(G, {
                    key: 0,
                    type: "error",
                    "show-icon": "",
                    title: h.value,
                    onClose: t[7] || (t[7] = (s) => h.value = "")
                  }, null, 8, [
                    "title"
                  ])) : p("", true)
                ]),
                a.value ? (i(), v("div", _t, [
                  l("div", gt, [
                    l("div", yt, [
                      bt,
                      Y.value ? (i(), _(u, {
                        key: 0,
                        size: "small",
                        type: "info",
                        effect: "plain"
                      }, {
                        default: n(() => [
                          r(d(Y.value), 1)
                        ]),
                        _: 1
                      })) : p("", true)
                    ]),
                    l("div", xt, [
                      o(u, {
                        type: (_b2 = (_a2 = te[a.value.status]) == null ? void 0 : _a2.type) != null ? _b2 : "info",
                        size: "small"
                      }, {
                        default: n(() => {
                          var _a3, _b3;
                          return [
                            r(d((_b3 = (_a3 = te[a.value.status]) == null ? void 0 : _a3.label) != null ? _b3 : a.value.status), 1)
                          ];
                        }),
                        _: 1
                      }, 8, [
                        "type"
                      ]),
                      a.value.status === "HealthChecking" && a.value.healthCheckRemainingSeconds != null ? (i(), _(u, {
                        key: 0,
                        type: "warning",
                        effect: "dark",
                        size: "small"
                      }, {
                        default: n(() => [
                          r(" \u5065\u5EB7\u89C2\u5BDF\u5012\u8BA1\u65F6\uFF1A" + d(a.value.healthCheckRemainingSeconds) + "s / " + d(a.value.healthCheckSeconds) + "s ", 1)
                        ]),
                        _: 1
                      })) : p("", true),
                      a.value.autoRolledBack ? (i(), _(u, {
                        key: 1,
                        size: "small",
                        type: "warning"
                      }, {
                        default: n(() => [
                          r(" \u5DF2\u89E6\u53D1\u81EA\u52A8\u56DE\u6EDA ")
                        ]),
                        _: 1
                      })) : p("", true),
                      l("span", ht, " \u8017\u65F6 " + d(Z(a.value.durationMs)), 1)
                    ])
                  ]),
                  o(Se, {
                    active: de.value,
                    "process-status": ce.value,
                    "finish-status": "success",
                    "align-center": "",
                    simple: ""
                  }, {
                    default: n(() => [
                      (i(true), v(R, null, j(q.value, (s) => (i(), _(we, {
                        key: s.key,
                        title: s.title
                      }, null, 8, [
                        "title"
                      ]))), 128))
                    ]),
                    _: 1
                  }, 8, [
                    "active",
                    "process-status"
                  ]),
                  a.value.isTerminal ? (i(), _(G, {
                    key: 0,
                    type: a.value.status === "Succeeded" ? "success" : a.value.autoRolledBack ? "warning" : "error",
                    "show-icon": "",
                    closable: false,
                    title: a.value.status === "Succeeded" ? `\u5347\u7EA7\u5DF2\u5B8C\u6210\uFF08\u603B\u8017\u65F6 ${Z(a.value.durationMs)}\uFF09` : a.value.autoRolledBack ? "\u5347\u7EA7\u672A\u901A\u8FC7\u5065\u5EB7\u68C0\u67E5\uFF0C\u5DF2\u81EA\u52A8\u56DE\u6EDA\u81F3\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u5E76\u6062\u590D\u8FD0\u884C" : "\u5347\u7EA7\u6267\u884C\u5931\u8D25",
                    description: a.value.errorMessage || void 0
                  }, null, 8, [
                    "type",
                    "title",
                    "description"
                  ])) : p("", true),
                  a.value.isTerminal && ee.value ? (i(), v("div", kt, [
                    wt,
                    o(y, {
                      type: "warning",
                      size: "small",
                      onClick: t[8] || (t[8] = (s) => se())
                    }, {
                      default: n(() => [
                        r(" \u524D\u5F80\u914D\u7F6E\u5BF9\u6BD4 .new ")
                      ]),
                      _: 1
                    })
                  ])) : p("", true),
                  a.value.backupPath ? (i(), v("div", St, [
                    r(" \u672C\u6B21\u65E5\u671F\u5907\u4EFD\u76EE\u5F55\uFF1A"),
                    l("code", Pt, d(a.value.backupPath), 1)
                  ])) : p("", true),
                  l("div", null, [
                    Ct,
                    a.value.steps.length > 0 ? (i(), _(Ce, {
                      key: 0
                    }, {
                      default: n(() => [
                        (i(true), v(R, null, j(a.value.steps, (s, oe) => (i(), _(Pe, {
                          key: oe,
                          type: s.isCompleted === false ? "primary" : s.isSuccess ? "success" : "danger",
                          timestamp: `${s.startedAt} \xB7 ${Z(s.durationMs)}`
                        }, {
                          default: n(() => [
                            l("div", Tt, [
                              l("span", null, d(s.stepName), 1),
                              o(u, {
                                size: "small",
                                effect: "plain",
                                class: "ml-1.5"
                              }, {
                                default: n(() => [
                                  r(d(s.stage), 1)
                                ]),
                                _: 2
                              }, 1024),
                              s.isCompleted === false ? (i(), _(u, {
                                key: 0,
                                size: "small",
                                type: "primary",
                                effect: "light",
                                class: "ml-1.5"
                              }, {
                                default: n(() => [
                                  r(" \u6267\u884C\u4E2D ")
                                ]),
                                _: 1
                              })) : p("", true)
                            ]),
                            l("div", zt, d(s.message), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type",
                          "timestamp"
                        ]))), 128))
                      ]),
                      _: 1
                    })) : (i(), v("div", Vt, "\u6B63\u5728\u7B49\u5F85\u540E\u53F0\u6267\u884C\u5668\u5199\u5165\u9996\u6761\u6B65\u9AA4..."))
                  ]),
                  a.value.isTerminal || a.value.skippedFiles.length > 0 ? (i(), v("div", $t, [
                    l("div", Bt, " \u4FDD\u7559\u767D\u540D\u5355\u8DF3\u8FC7\u4E0E .new \u53C2\u8003\u6E05\u5355\uFF08\u5171 " + d(a.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    a.value.skippedFiles.length > 0 ? (i(), _(Te, {
                      key: 0,
                      data: a.value.skippedFiles,
                      size: "small",
                      border: ""
                    }, {
                      default: n(() => [
                        o(J, {
                          label: "\u73B0\u7F51\u4FDD\u7559\u6587\u4EF6",
                          prop: "relativePath",
                          "min-width": "165"
                        }),
                        o(J, {
                          label: "\u5904\u7406\u52A8\u4F5C",
                          width: "155"
                        }, {
                          default: n(({ row: s }) => [
                            o(u, {
                              type: le(s.action).type,
                              size: "small"
                            }, {
                              default: n(() => [
                                r(d(le(s.action).label), 1)
                              ]),
                              _: 2
                            }, 1032, [
                              "type"
                            ])
                          ]),
                          _: 1
                        }),
                        o(J, {
                          label: "\u65B0\u7248\u672C\u53C2\u8003\u6587\u4EF6 (.new)",
                          prop: "newFileRelativePath",
                          "min-width": "175"
                        }, {
                          default: n(({ row: s }) => [
                            s.newFileRelativePath ? (i(), v("div", Ft, [
                              l("code", Rt, d(s.newFileRelativePath), 1),
                              a.value.isTerminal ? (i(), _(y, {
                                key: 0,
                                link: "",
                                type: "primary",
                                size: "small",
                                onClick: (oe) => se(s.relativePath)
                              }, {
                                default: n(() => [
                                  r(" \u5BF9\u6BD4 ")
                                ]),
                                _: 2
                              }, 1032, [
                                "onClick"
                              ])) : p("", true)
                            ])) : (i(), v("span", Ut, "-"))
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])) : (i(), v("div", Lt, " \u672C\u6B21\u5347\u7EA7\u5305\u672A\u547D\u4E2D\u9700\u8981\u4FDD\u7559\u8DF3\u8FC7\u7684\u73B0\u7F51\u6587\u4EF6\u3002 "))
                  ])) : p("", true)
                ])) : p("", true)
              ])) : p("", true)
            ];
          }),
          _: 1
        }, 8, [
          "modelValue",
          "title"
        ]);
      };
    }
  });
}));
export {
  At as _,
  __tla
};
