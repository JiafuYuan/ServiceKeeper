var __defProp = Object.defineProperty;
var __getOwnPropSymbols = Object.getOwnPropertySymbols;
var __hasOwnProp = Object.prototype.hasOwnProperty;
var __propIsEnum = Object.prototype.propertyIsEnumerable;
var __defNormalProp = (obj, key, value) => key in obj ? __defProp(obj, key, { enumerable: true, configurable: true, writable: true, value }) : obj[key] = value;
var __spreadValues = (a, b2) => {
  for (var prop in b2 || (b2 = {}))
    if (__hasOwnProp.call(b2, prop))
      __defNormalProp(a, prop, b2[prop]);
  if (__getOwnPropSymbols)
    for (var prop of __getOwnPropSymbols(b2)) {
      if (__propIsEnum.call(b2, prop))
        __defNormalProp(a, prop, b2[prop]);
    }
  return a;
};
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
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as Pe, q as d, y as ie, A as Me, r as g, o as u, c as b, h as C, i as l, f as k, Q as N, g as s, U as f, b as n, V, aQ as $e, R as De, e as h, a4 as Re, aS as Ve, ad as Te, al as ze, aA as T, aP as se, __tla as __tla_0 } from "./index-CDYRLFwy.js";
import { R as Ee, P as Ie, __tla as __tla_1 } from "./refresh-BiF9AbNq.js";
import { u as K, __tla as __tla_2 } from "./hooks-NAIvZLkS.js";
import Ke, { __tla as __tla_3 } from "./form-Beo2ajtu.js";
import { _ as We, __tla as __tla_4 } from "./BootstrapServiceDrawer.vue_vue_type_script_setup_true_lang-_yw4ZpsV.js";
import { _ as Ae, __tla as __tla_5 } from "./ConfigDrawer.vue_vue_type_script_setup_true_lang-CfnpbZil.js";
import { _ as Ue, __tla as __tla_6 } from "./UpgradeDrawer.vue_vue_type_script_setup_true_lang-Bjq7uLlU.js";
import { _ as Be, __tla as __tla_7 } from "./BackupRollbackDrawer.vue_vue_type_script_setup_true_lang-B2V_EAYA.js";
import { _ as Fe, __tla as __tla_8 } from "./LogViewerDrawer.vue_vue_type_script_setup_true_lang-pQXWEIZs.js";
import { g as Le, a as Oe, D as qe, c as Qe, u as je, i as Ge, s as He, r as Je, b as Xe, d as Ye, e as Ze, f as we, __tla as __tla_9 } from "./service-X13EO_ZV.js";
import { A as ea } from "./add-circle-line-Cw_F_RXn.js";
import "./sortable.esm-DI2ApVGn.js";
import { __tla as __tla_10 } from "./epTheme-CODC9gzF.js";
import { __tla as __tla_11 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-D8pxWWky.js";
import { __tla as __tla_12 } from "./config-DrMPLLom.js";
import { __tla as __tla_13 } from "./HostPathPickerDialog.vue_vue_type_script_setup_true_lang-C4PAQvOR.js";
import { __tla as __tla_14 } from "./ConfigDiffDialog-C9ebe_vc.js";
import { __tla as __tla_15 } from "./upgrade-2cQjhmB7.js";
import { __tla as __tla_16 } from "./monitor-BHukyEPC.js";
let Va;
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
  })(),
  (() => {
    try {
      return __tla_4;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_5;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_6;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_7;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_8;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_9;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_10;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_11;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_12;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_13;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_14;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_15;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_16;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let aa, ta, la, na, ia, sa, oa, ra, da, ua;
  aa = {
    class: "main"
  };
  ta = {
    class: "flex flex-wrap items-center justify-between gap-2 w-full"
  };
  la = {
    class: "text-xs mt-1 break-all"
  };
  na = {
    class: "font-mono"
  };
  ia = {
    class: "flex items-center gap-1.5"
  };
  sa = {
    class: "font-mono font-medium"
  };
  oa = {
    key: 0,
    class: "text-xs text-gray-400 truncate"
  };
  ra = {
    key: 1,
    class: "text-gray-400"
  };
  da = {
    class: "text-xs text-gray-500"
  };
  ua = {
    class: "flex flex-wrap items-center gap-1"
  };
  Va = Pe({
    name: "KeeperServices",
    __name: "index",
    setup(ca) {
      const j = d(), G = d(), z = d(false), W = d(false), c = d(null), A = d([]), m = d({}), U = d(false), E = d(false), B = d(null), x = d(false), P = d(null), F = d(false), H = d(null), L = d(false), J = d(null), p = ie({
        keyword: "",
        status: "",
        monitorEnabled: void 0,
        skipCount: 1,
        maxResultCount: 15
      }), M = ie({
        total: 0,
        pageSize: 15,
        currentPage: 1,
        background: true
      }), O = {
        Unknown: {
          label: "\u672A\u77E5",
          type: "info"
        },
        NotInstalled: {
          label: "\u672A\u5B89\u88C5",
          type: "info"
        },
        Stopped: {
          label: "\u5DF2\u505C\u6B62",
          type: "warning"
        },
        Starting: {
          label: "\u542F\u52A8\u4E2D",
          type: "primary"
        },
        Running: {
          label: "\u8FD0\u884C\u4E2D",
          type: "success"
        },
        Stopping: {
          label: "\u505C\u6B62\u4E2D",
          type: "warning"
        },
        Paused: {
          label: "\u5DF2\u6682\u505C",
          type: "warning"
        },
        Error: {
          label: "\u5F02\u5E38",
          type: "danger"
        }
      }, oe = [
        {
          label: "\u8FD0\u884C\u4E2D",
          value: "Running"
        },
        {
          label: "\u5DF2\u505C\u6B62",
          value: "Stopped"
        },
        {
          label: "\u672A\u5B89\u88C5",
          value: "NotInstalled"
        },
        {
          label: "\u542F\u52A8\u4E2D",
          value: "Starting"
        },
        {
          label: "\u505C\u6B62\u4E2D",
          value: "Stopping"
        },
        {
          label: "\u5DF2\u6682\u505C",
          value: "Paused"
        },
        {
          label: "\u5F02\u5E38",
          value: "Error"
        },
        {
          label: "\u672A\u77E5",
          value: "Unknown"
        }
      ], re = [
        {
          label: "\u670D\u52A1\u540D",
          prop: "serviceName",
          minWidth: 150,
          slot: "serviceName"
        },
        {
          label: "\u5C55\u793A\u540D",
          prop: "displayName",
          minWidth: 150,
          showOverflowTooltip: true
        },
        {
          label: "\u72B6\u6001",
          prop: "lastKnownStatus",
          width: 100,
          slot: "status"
        },
        {
          label: "\u5DE5\u4F5C\u76EE\u5F55",
          prop: "workDirectory",
          minWidth: 200,
          showOverflowTooltip: true
        },
        {
          label: "\u4E3B\u7A0B\u5E8F",
          prop: "executablePath",
          minWidth: 170,
          showOverflowTooltip: true
        },
        {
          label: "\u5F53\u524D\u7248\u672C",
          prop: "currentVersion",
          width: 110,
          slot: "currentVersion"
        },
        {
          label: "\u6700\u540E\u5DE1\u68C0\u65F6\u95F4",
          prop: "lastCheckTime",
          width: 165,
          slot: "lastCheckTime"
        },
        {
          label: "\u64CD\u4F5C",
          fixed: "right",
          width: 490,
          slot: "operation"
        }
      ];
      function X() {
        return __async(this, null, function* () {
          W.value = true;
          try {
            const e = yield Le();
            c.value = e.data;
          } finally {
            W.value = false;
          }
        });
      }
      function r() {
        return __async(this, null, function* () {
          z.value = true;
          try {
            const e = __spreadValues({}, Re(p));
            e.keyword || delete e.keyword, e.status || delete e.status, (e.monitorEnabled === void 0 || e.monitorEnabled === "") && delete e.monitorEnabled;
            const a = yield Oe(e);
            A.value = a.data.items, M.total = a.data.totalCount;
          } finally {
            z.value = false;
          }
        });
      }
      function de() {
        var _a;
        (_a = j.value) == null ? void 0 : _a.resetFields(), p.keyword = "", p.status = "", p.monitorEnabled = void 0, p.skipCount = 1, M.currentPage = 1, r();
      }
      function ue(e) {
        p.maxResultCount = e, M.pageSize = e, r();
      }
      function ce(e) {
        p.skipCount = e, M.currentPage = e, r();
      }
      const Y = [
        "Stopped",
        "Starting",
        "Running",
        "Stopping",
        "Paused"
      ];
      function q(e) {
        return Y.includes(e.lastKnownStatus);
      }
      function pe(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && !q(e);
      }
      function Z(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Stopped" || e.lastKnownStatus === "Paused");
      }
      function w(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Running" || e.lastKnownStatus === "Paused");
      }
      function ee(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Running" || e.lastKnownStatus === "Paused");
      }
      function ae(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Stopped" || e.lastKnownStatus === "Running" || e.lastKnownStatus === "Paused");
      }
      function te(e) {
        return e.deployMode === "WebDirectory" ? true : !q(e);
      }
      function le(e = "\u65B0\u589E", a) {
        var _a, _b, _c, _d, _e2, _f, _g, _h, _i, _j, _k, _l, _m, _n, _o;
        const i = e === "\u7F16\u8F91" && a != null && Y.includes(a.lastKnownStatus), _ = {
          serviceName: (_a = a == null ? void 0 : a.serviceName) != null ? _a : "",
          deployMode: (_b = a == null ? void 0 : a.deployMode) != null ? _b : "WindowsService",
          displayName: (_c = a == null ? void 0 : a.displayName) != null ? _c : "",
          description: (_d = a == null ? void 0 : a.description) != null ? _d : "",
          workDirectory: (_e2 = a == null ? void 0 : a.workDirectory) != null ? _e2 : "",
          executablePath: (_f = a == null ? void 0 : a.executablePath) != null ? _f : "",
          arguments: (_g = a == null ? void 0 : a.arguments) != null ? _g : "",
          stdoutLogPath: (_h = a == null ? void 0 : a.stdoutLogPath) != null ? _h : "",
          stderrLogPath: (_i = a == null ? void 0 : a.stderrLogPath) != null ? _i : "",
          preservePatterns: ((_j = a == null ? void 0 : a.preservePatterns) == null ? void 0 : _j.length) ? [
            ...a.preservePatterns
          ] : [
            ...qe
          ],
          stopTimeoutSeconds: (_k = a == null ? void 0 : a.stopTimeoutSeconds) != null ? _k : 30,
          healthCheckSeconds: (_l = a == null ? void 0 : a.healthCheckSeconds) != null ? _l : 15,
          autoRollbackOnFail: (_m = a == null ? void 0 : a.autoRollbackOnFail) != null ? _m : true,
          monitorEnabled: (_n = a == null ? void 0 : a.monitorEnabled) != null ? _n : true,
          currentVersion: (_o = a == null ? void 0 : a.currentVersion) != null ? _o : ""
        };
        Ve({
          title: `${e}\u6258\u7BA1\u670D\u52A1`,
          props: {
            formInline: _,
            disableServiceName: i,
            serviceId: a == null ? void 0 : a.id
          },
          width: "780px",
          draggable: true,
          fullscreen: Te(),
          fullscreenIcon: true,
          closeOnClickModal: false,
          contentRenderer: () => ze(Ke, {
            ref: G,
            formInline: _,
            disableServiceName: i,
            serviceId: a == null ? void 0 : a.id
          }),
          beforeSure: (D, { options: y }) => {
            var _a2;
            const R = (_a2 = G.value) == null ? void 0 : _a2.getRef(), S = y.props.formInline;
            R == null ? void 0 : R.validate((Q) => __async(this, null, function* () {
              if (Q) try {
                e === "\u65B0\u589E" ? (yield Qe(S), T(`\u6258\u7BA1\u670D\u52A1\u300C${S.displayName}\u300D\u5DF2\u521B\u5EFA`, {
                  type: "success"
                })) : a && (yield je(a.id, S), T(`\u6258\u7BA1\u670D\u52A1\u300C${S.displayName}\u300D\u5DF2\u66F4\u65B0`, {
                  type: "success"
                })), D(), r();
              } catch (e2) {
              }
            }));
          }
        });
      }
      function $(e, a, i, _, D = "warning") {
        return __async(this, null, function* () {
          if (_) try {
            yield se.confirm(_, `\u786E\u8BA4${a}`, {
              confirmButtonText: `\u786E\u8BA4${a}`,
              cancelButtonText: "\u53D6\u6D88",
              type: D
            });
          } catch (e2) {
            return;
          }
          m.value[e.id] = true;
          try {
            const y = yield i();
            T(y.data.message || `${a}\u5B8C\u6210`, {
              type: y.data.isSuccess ? "success" : "error"
            }), yield r();
          } catch (e2) {
          } finally {
            m.value[e.id] = false;
          }
        });
      }
      function ne(e, a, i = false) {
        B.value = {
          id: e.id,
          serviceName: e.serviceName,
          deployMode: e.deployMode,
          displayName: e.displayName,
          initialFilePath: a,
          autoDiffNew: i
        }, E.value = true;
      }
      function me(e) {
        var _a, _b, _c;
        const a = A.value.find((i) => i.id === e.serviceId);
        if (!a) {
          B.value = {
            id: e.serviceId,
            serviceName: ((_a = P.value) == null ? void 0 : _a.serviceName) || "",
            deployMode: (_b = P.value) == null ? void 0 : _b.deployMode,
            displayName: (_c = P.value) == null ? void 0 : _c.displayName,
            initialFilePath: e.relativePath,
            autoDiffNew: true
          }, x.value = false, E.value = true;
          return;
        }
        x.value = false, ne(a, e.relativePath, true);
      }
      function ve(e) {
        P.value = {
          id: e.id,
          serviceName: e.serviceName,
          deployMode: e.deployMode,
          displayName: e.displayName,
          currentVersion: e.currentVersion,
          preservePatterns: e.preservePatterns,
          autoRollbackOnFail: e.autoRollbackOnFail,
          stopTimeoutSeconds: e.stopTimeoutSeconds,
          healthCheckSeconds: e.healthCheckSeconds
        }, x.value = true;
      }
      function fe(e) {
        H.value = {
          id: e.id,
          serviceName: e.serviceName,
          deployMode: e.deployMode,
          displayName: e.displayName,
          currentVersion: e.currentVersion
        }, F.value = true;
      }
      function ye(e) {
        J.value = {
          id: e.id,
          serviceName: e.serviceName,
          displayName: e.displayName
        }, L.value = true;
      }
      function ge(e) {
        $(e, "\u5B89\u88C5\u670D\u52A1", () => Ge(e.id), `\u786E\u5B9A\u5C06\u300C${e.serviceName}\u300D\u901A\u8FC7 NSSM \u6CE8\u518C\u4E3A Windows \u670D\u52A1\u5417\uFF1F`, "warning");
      }
      function be(e) {
        $(e, "\u542F\u52A8\u670D\u52A1", () => we(e.id));
      }
      function ke(e) {
        $(e, "\u505C\u6B62\u670D\u52A1", () => He(e.id), `\u786E\u5B9A\u505C\u6B62\u8FD0\u884C\u4E2D\u7684\u670D\u52A1\u300C${e.serviceName}\u300D\u5417\uFF1F`, "warning");
      }
      function _e(e) {
        $(e, "\u91CD\u542F\u670D\u52A1", () => Je(e.id), `\u786E\u5B9A\u91CD\u542F\u670D\u52A1\u300C${e.serviceName}\u300D\u5417\uFF1F`, "warning");
      }
      function Se(e) {
        $(e, "\u5378\u8F7D\u670D\u52A1", () => Xe(e.id), `\u9AD8\u98CE\u9669\u64CD\u4F5C\uFF1A\u786E\u5B9A\u4ECE Windows \u670D\u52A1\u7BA1\u7406\u5668\u4E2D\u5378\u8F7D\u300C${e.serviceName}\u300D\u5417\uFF1F\u6B64\u64CD\u4F5C\u4E0D\u4F1A\u5220\u9664\u7A0B\u5E8F\u76EE\u5F55\u6587\u4EF6\u3002`, "error");
      }
      function he(e) {
        return __async(this, null, function* () {
          var _a, _b;
          m.value[e.id] = true;
          try {
            const a = yield Ye(e.id), i = (_b = (_a = O[a.data.lastKnownStatus]) == null ? void 0 : _a.label) != null ? _b : a.data.lastKnownStatus;
            T(`\u300C${e.serviceName}\u300D\u6700\u65B0\u72B6\u6001\uFF1A${i}`, {
              type: "info"
            }), yield r();
          } finally {
            m.value[e.id] = false;
          }
        });
      }
      function Ce(e) {
        return __async(this, null, function* () {
          try {
            yield se.confirm(`\u786E\u5B9A\u5220\u9664\u6258\u7BA1\u670D\u52A1\u8BB0\u5F55\u300C${e.serviceName}\u300D\u5417\uFF1F\uFF08\u4E0D\u4F1A\u81EA\u52A8\u5378\u8F7D Windows \u670D\u52A1\uFF0C\u8BF7\u5148\u786E\u8BA4\u5DF2\u505C\u6B62\u5E76\u5378\u8F7D\uFF09`, "\u786E\u8BA4\u5220\u9664", {
              confirmButtonText: "\u5220\u9664",
              cancelButtonText: "\u53D6\u6D88",
              type: "error"
            });
          } catch (e2) {
            return;
          }
          m.value[e.id] = true;
          try {
            yield Ze(e.id), T(`\u5DF2\u5220\u9664\u300C${e.serviceName}\u300D`, {
              type: "success"
            }), yield r();
          } catch (e2) {
          } finally {
            m.value[e.id] = false;
          }
        });
      }
      return Me(() => {
        X(), r();
      }), (e, a) => {
        const i = g("el-button"), _ = g("el-alert"), D = g("el-input"), y = g("el-form-item"), R = g("el-option"), S = g("el-select"), Q = g("el-form"), I = g("el-tag"), Ne = g("pure-table");
        return u(), b("div", aa, [
          c.value ? (u(), C(_, {
            key: 0,
            type: c.value.isAvailable ? "success" : "error",
            "show-icon": "",
            closable: false,
            class: "mb-3"
          }, {
            title: l(() => [
              k("div", ta, [
                k("span", null, [
                  c.value.isAvailable ? (u(), b(N, {
                    key: 0
                  }, [
                    s(" NSSM \u8FD0\u884C\u73AF\u5883\u5C31\u7EEA \xB7 \u7248\u672C " + f(c.value.version || "unknown") + " \xB7 \u6765\u6E90\uFF1A" + f(c.value.source), 1)
                  ], 64)) : (u(), b(N, {
                    key: 1
                  }, [
                    s(" \u672A\u63A2\u6D4B\u5230 NSSM \u53EF\u6267\u884C\u6587\u4EF6\uFF0C\u5F53\u524D\u65E0\u6CD5\u6267\u884C\u5B89\u88C5 / \u542F\u505C / \u5378\u8F7D\u63A7\u5236\u64CD\u4F5C ")
                  ], 64))
                ]),
                n(i, {
                  size: "small",
                  link: "",
                  type: "primary",
                  loading: W.value,
                  onClick: X
                }, {
                  default: l(() => [
                    s(" \u91CD\u65B0\u63A2\u6D4B ")
                  ]),
                  _: 1
                }, 8, [
                  "loading"
                ])
              ])
            ]),
            default: l(() => [
              k("div", la, [
                c.value.isAvailable ? (u(), b(N, {
                  key: 0
                }, [
                  s(" \u8DEF\u5F84\uFF1A"),
                  k("code", na, f(c.value.resolvedPath), 1)
                ], 64)) : (u(), b(N, {
                  key: 1
                }, [
                  s(f(c.value.message), 1)
                ], 64))
              ])
            ]),
            _: 1
          }, 8, [
            "type"
          ])) : V("", true),
          n(Q, {
            ref_key: "searchFormRef",
            ref: j,
            inline: true,
            model: p,
            class: "search-form bg-bg_color w-[99/100] pl-6 pt-[12px] overflow-auto"
          }, {
            default: l(() => [
              n(y, {
                label: "\u5173\u952E\u8BCD",
                prop: "keyword"
              }, {
                default: l(() => [
                  n(D, {
                    modelValue: p.keyword,
                    "onUpdate:modelValue": a[0] || (a[0] = (o) => p.keyword = o),
                    placeholder: "\u670D\u52A1\u540D / \u5C55\u793A\u540D / \u76EE\u5F55",
                    clearable: "",
                    class: "!w-[220px]",
                    onKeyup: $e(r, [
                      "enter"
                    ])
                  }, null, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              n(y, {
                label: "\u670D\u52A1\u72B6\u6001",
                prop: "status"
              }, {
                default: l(() => [
                  n(S, {
                    modelValue: p.status,
                    "onUpdate:modelValue": a[1] || (a[1] = (o) => p.status = o),
                    placeholder: "\u5168\u90E8\u72B6\u6001",
                    clearable: "",
                    class: "!w-[140px]"
                  }, {
                    default: l(() => [
                      (u(), b(N, null, De(oe, (o) => n(R, {
                        key: o.value,
                        label: o.label,
                        value: o.value
                      }, null, 8, [
                        "label",
                        "value"
                      ])), 64))
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              n(y, {
                label: "\u5DE1\u68C0\u76D1\u63A7",
                prop: "monitorEnabled"
              }, {
                default: l(() => [
                  n(S, {
                    modelValue: p.monitorEnabled,
                    "onUpdate:modelValue": a[2] || (a[2] = (o) => p.monitorEnabled = o),
                    placeholder: "\u5168\u90E8",
                    clearable: "",
                    class: "!w-[110px]"
                  }, {
                    default: l(() => [
                      n(R, {
                        label: "\u5DF2\u5F00\u542F",
                        value: true
                      }),
                      n(R, {
                        label: "\u5DF2\u5173\u95ED",
                        value: false
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              n(y, null, {
                default: l(() => [
                  n(i, {
                    type: "primary",
                    icon: h(K)("ri:search-line"),
                    loading: z.value,
                    onClick: r
                  }, {
                    default: l(() => [
                      s(" \u641C\u7D22 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ]),
                  n(i, {
                    icon: h(K)(h(Ee)),
                    onClick: de
                  }, {
                    default: l(() => [
                      s(" \u91CD\u7F6E ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon"
                  ])
                ]),
                _: 1
              })
            ]),
            _: 1
          }, 8, [
            "model"
          ]),
          n(h(Ie), {
            title: "\u6258\u7BA1\u670D\u52A1\u5217\u8868",
            columns: re,
            onRefresh: r
          }, {
            buttons: l(() => [
              n(i, {
                type: "success",
                plain: "",
                icon: h(K)("ri:file-zip-line"),
                onClick: a[3] || (a[3] = (o) => U.value = true)
              }, {
                default: l(() => [
                  s(" \u4E0A\u4F20\u538B\u7F29\u5305\u4E00\u952E\u5EFA\u670D ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ]),
              n(i, {
                type: "primary",
                icon: h(K)(h(ea)),
                onClick: a[4] || (a[4] = (o) => le("\u65B0\u589E"))
              }, {
                default: l(() => [
                  s(" \u65B0\u589E\u6258\u7BA1\u670D\u52A1 ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ])
            ]),
            default: l(({ size: o, dynamicColumns: xe }) => [
              n(Ne, {
                "row-key": "id",
                adaptive: "",
                adaptiveConfig: {
                  offsetBottom: 108
                },
                "align-whole": "left",
                "table-layout": "auto",
                loading: z.value,
                size: o,
                data: A.value,
                columns: xe,
                pagination: M,
                paginationSmall: o === "small",
                "header-cell-style": {
                  background: "var(--el-fill-color-light)",
                  color: "var(--el-text-color-primary)"
                },
                onPageSizeChange: ue,
                onPageCurrentChange: ce
              }, {
                serviceName: l(({ row: t }) => [
                  k("div", ia, [
                    k("span", sa, f(t.serviceName), 1),
                    t.deployMode === "WebDirectory" ? (u(), C(I, {
                      key: 0,
                      size: "small",
                      type: "primary",
                      effect: "plain"
                    }, {
                      default: l(() => [
                        s(" Web\u76EE\u5F55 ")
                      ]),
                      _: 1
                    })) : V("", true)
                  ]),
                  t.description ? (u(), b("div", oa, f(t.description), 1)) : V("", true)
                ]),
                status: l(({ row: t }) => {
                  var _a, _b;
                  return [
                    t.deployMode === "WebDirectory" ? (u(), C(I, {
                      key: 0,
                      type: "primary",
                      effect: "light",
                      size: "small"
                    }, {
                      default: l(() => [
                        s(" \u76EE\u5F55\u53D1\u5E03 ")
                      ]),
                      _: 1
                    })) : (u(), C(I, {
                      key: 1,
                      type: (_b = (_a = O[t.lastKnownStatus]) == null ? void 0 : _a.type) != null ? _b : "info",
                      size: "small"
                    }, {
                      default: l(() => {
                        var _a2, _b2;
                        return [
                          s(f((_b2 = (_a2 = O[t.lastKnownStatus]) == null ? void 0 : _a2.label) != null ? _b2 : t.lastKnownStatus), 1)
                        ];
                      }),
                      _: 2
                    }, 1032, [
                      "type"
                    ]))
                  ];
                }),
                currentVersion: l(({ row: t }) => [
                  t.currentVersion ? (u(), C(I, {
                    key: 0,
                    size: "small",
                    effect: "plain"
                  }, {
                    default: l(() => [
                      s(f(t.currentVersion), 1)
                    ]),
                    _: 2
                  }, 1024)) : (u(), b("span", ra, "-"))
                ]),
                lastCheckTime: l(({ row: t }) => [
                  k("span", da, f(t.lastCheckTime || "\u5C1A\u672A\u5DE1\u68C0"), 1)
                ]),
                operation: l(({ row: t }) => [
                  k("div", ua, [
                    t.deployMode !== "WebDirectory" ? (u(), b(N, {
                      key: 0
                    }, [
                      n(i, {
                        link: "",
                        type: "primary",
                        size: "small",
                        loading: m.value[t.id],
                        disabled: !pe(t),
                        title: q(t) ? "\u670D\u52A1\u5DF2\u5B89\u88C5" : "\u6CE8\u518C\u4E3A Windows \u670D\u52A1",
                        onClick: (v) => ge(t)
                      }, {
                        default: l(() => [
                          s(" \u5B89\u88C5 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(i, {
                        link: "",
                        type: "success",
                        size: "small",
                        loading: m.value[t.id],
                        disabled: !Z(t),
                        title: Z(t) ? "\u542F\u52A8\u670D\u52A1" : "\u4EC5\u5DF2\u5B89\u88C5\u4E14\u5DF2\u505C\u6B62/\u6682\u505C\u7684\u670D\u52A1\u53EF\u542F\u52A8",
                        onClick: (v) => be(t)
                      }, {
                        default: l(() => [
                          s(" \u542F\u52A8 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(i, {
                        link: "",
                        type: "warning",
                        size: "small",
                        loading: m.value[t.id],
                        disabled: !w(t),
                        title: w(t) ? "\u505C\u6B62\u670D\u52A1" : "\u4EC5\u8FD0\u884C\u4E2D\u6216\u5DF2\u6682\u505C\u7684\u670D\u52A1\u53EF\u505C\u6B62",
                        onClick: (v) => ke(t)
                      }, {
                        default: l(() => [
                          s(" \u505C\u6B62 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(i, {
                        link: "",
                        type: "primary",
                        size: "small",
                        loading: m.value[t.id],
                        disabled: !ee(t),
                        title: ee(t) ? "\u91CD\u542F\u670D\u52A1" : "\u4EC5\u8FD0\u884C\u4E2D\u6216\u5DF2\u6682\u505C\u7684\u670D\u52A1\u53EF\u91CD\u542F",
                        onClick: (v) => _e(t)
                      }, {
                        default: l(() => [
                          s(" \u91CD\u542F ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(i, {
                        link: "",
                        type: "danger",
                        size: "small",
                        loading: m.value[t.id],
                        disabled: !ae(t),
                        title: ae(t) ? "\u5378\u8F7D Windows \u670D\u52A1" : "\u4EC5\u5DF2\u5B89\u88C5\u7684\u670D\u52A1\u53EF\u5378\u8F7D",
                        onClick: (v) => Se(t)
                      }, {
                        default: l(() => [
                          s(" \u5378\u8F7D ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(i, {
                        link: "",
                        type: "info",
                        size: "small",
                        loading: m.value[t.id],
                        onClick: (v) => he(t)
                      }, {
                        default: l(() => [
                          s(" \u5237\u65B0\u72B6\u6001 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "onClick"
                      ])
                    ], 64)) : V("", true),
                    n(i, {
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: (v) => ne(t)
                    }, {
                      default: l(() => [
                        s(f(t.deployMode === "WebDirectory" ? "\u76EE\u5F55\u6587\u4EF6" : "\u914D\u7F6E\u7BA1\u7406"), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    n(i, {
                      link: "",
                      type: "success",
                      size: "small",
                      onClick: (v) => ve(t)
                    }, {
                      default: l(() => [
                        s(f(t.deployMode === "WebDirectory" ? "\u53D1\u5E03" : "\u5347\u7EA7"), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    n(i, {
                      link: "",
                      type: "warning",
                      size: "small",
                      onClick: (v) => fe(t)
                    }, {
                      default: l(() => [
                        s(" \u5907\u4EFD\u56DE\u6EDA ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    t.deployMode !== "WebDirectory" ? (u(), C(i, {
                      key: 1,
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: (v) => ye(t)
                    }, {
                      default: l(() => [
                        s(" \u5B9E\u65F6\u65E5\u5FD7 ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ])) : V("", true),
                    n(i, {
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: (v) => le("\u7F16\u8F91", t)
                    }, {
                      default: l(() => [
                        s(" \u7F16\u8F91 ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    n(i, {
                      link: "",
                      type: "danger",
                      size: "small",
                      loading: m.value[t.id],
                      disabled: !te(t),
                      title: te(t) ? "\u5220\u9664\u6258\u7BA1\u8BB0\u5F55" : "\u8BF7\u5148\u5378\u8F7D Windows \u670D\u52A1\u540E\u518D\u5220\u9664\u8BB0\u5F55",
                      onClick: (v) => Ce(t)
                    }, {
                      default: l(() => [
                        s(" \u5220\u9664 ")
                      ]),
                      _: 2
                    }, 1032, [
                      "loading",
                      "disabled",
                      "title",
                      "onClick"
                    ])
                  ])
                ]),
                _: 2
              }, 1032, [
                "loading",
                "size",
                "data",
                "columns",
                "pagination",
                "paginationSmall"
              ])
            ]),
            _: 1
          }),
          n(We, {
            visible: U.value,
            "onUpdate:visible": a[5] || (a[5] = (o) => U.value = o),
            onCreated: r
          }, null, 8, [
            "visible"
          ]),
          n(Ae, {
            visible: E.value,
            "onUpdate:visible": a[6] || (a[6] = (o) => E.value = o),
            service: B.value,
            onRestarted: r
          }, null, 8, [
            "visible",
            "service"
          ]),
          n(Ue, {
            visible: x.value,
            "onUpdate:visible": a[7] || (a[7] = (o) => x.value = o),
            service: P.value,
            onCompleted: r,
            onPreserveUpdated: r,
            onOpenConfigDiff: me
          }, null, 8, [
            "visible",
            "service"
          ]),
          n(Be, {
            visible: F.value,
            "onUpdate:visible": a[8] || (a[8] = (o) => F.value = o),
            service: H.value,
            onCompleted: r
          }, null, 8, [
            "visible",
            "service"
          ]),
          n(Fe, {
            visible: L.value,
            "onUpdate:visible": a[9] || (a[9] = (o) => L.value = o),
            service: J.value
          }, null, 8, [
            "visible",
            "service"
          ])
        ]);
      };
    }
  });
}));
export {
  __tla,
  Va as default
};
