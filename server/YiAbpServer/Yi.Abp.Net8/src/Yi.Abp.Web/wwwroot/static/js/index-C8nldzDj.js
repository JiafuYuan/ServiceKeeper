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
import { d as Ne, q as d, y as le, A as xe, r as g, o as u, c as b, h, i as l, f as k, Q as C, g as i, U as f, b as n, V, aQ as Pe, R as Re, e as N, a4 as $e, aS as Ve, ad as De, al as Me, aA as D, aP as ne, __tla as __tla_0 } from "./index-CgKz9MIP.js";
import { R as Te, P as Ee, __tla as __tla_1 } from "./refresh--srGmd02.js";
import { u as F, __tla as __tla_2 } from "./hooks-DiD-x0J6.js";
import ze, { __tla as __tla_3 } from "./form-B4bwUJib.js";
import { _ as Ke, __tla as __tla_4 } from "./ConfigDrawer.vue_vue_type_script_setup_true_lang-CMvVUpF1.js";
import { _ as We, __tla as __tla_5 } from "./UpgradeDrawer.vue_vue_type_script_setup_true_lang-_sSQu9I_.js";
import { _ as Ae, __tla as __tla_6 } from "./BackupRollbackDrawer.vue_vue_type_script_setup_true_lang-DSCLGG2z.js";
import { _ as Ie, __tla as __tla_7 } from "./LogViewerDrawer.vue_vue_type_script_setup_true_lang-8L3tfXn9.js";
import { g as Be, a as Ue, D as Fe, c as Le, u as Oe, i as qe, s as Qe, r as je, b as Ge, d as He, e as Je, f as Xe, __tla as __tla_8 } from "./service-BvDYF1k6.js";
import { A as Ye } from "./add-circle-line-Cw_F_RXn.js";
import "./sortable.esm-DI2ApVGn.js";
import { __tla as __tla_9 } from "./epTheme-VX-m8QtA.js";
import { __tla as __tla_10 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-Bqq0Y-VW.js";
import { __tla as __tla_11 } from "./config-Bp_cUc18.js";
import { __tla as __tla_12 } from "./HostPathPickerDialog.vue_vue_type_script_setup_true_lang-A-yr5bAB.js";
import { __tla as __tla_13 } from "./upgrade-UQHEx3OM.js";
import { __tla as __tla_14 } from "./monitor-DDYgzMf_.js";
let Pa;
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
  })()
]).then(() => __async(void 0, null, function* () {
  let Ze, we, ea, aa, ta, la, na, ia, sa, oa;
  Ze = {
    class: "main"
  };
  we = {
    class: "flex flex-wrap items-center justify-between gap-2 w-full"
  };
  ea = {
    class: "text-xs mt-1 break-all"
  };
  aa = {
    class: "font-mono"
  };
  ta = {
    class: "flex items-center gap-1.5"
  };
  la = {
    class: "font-mono font-medium"
  };
  na = {
    key: 0,
    class: "text-xs text-gray-400 truncate"
  };
  ia = {
    key: 1,
    class: "text-gray-400"
  };
  sa = {
    class: "text-xs text-gray-500"
  };
  oa = {
    class: "flex flex-wrap items-center gap-1"
  };
  Pa = Ne({
    name: "KeeperServices",
    __name: "index",
    setup(ra) {
      const L = d(), O = d(), M = d(false), E = d(false), c = d(null), q = d([]), m = d({}), z = d(false), Q = d(null), K = d(false), j = d(null), W = d(false), G = d(null), A = d(false), H = d(null), p = le({
        keyword: "",
        status: "",
        monitorEnabled: void 0,
        skipCount: 1,
        maxResultCount: 15
      }), x = le({
        total: 0,
        pageSize: 15,
        currentPage: 1,
        background: true
      }), I = {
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
      }, ie = [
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
      ], se = [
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
      function J() {
        return __async(this, null, function* () {
          E.value = true;
          try {
            const e = yield Be();
            c.value = e.data;
          } finally {
            E.value = false;
          }
        });
      }
      function r() {
        return __async(this, null, function* () {
          M.value = true;
          try {
            const e = __spreadValues({}, $e(p));
            e.keyword || delete e.keyword, e.status || delete e.status, (e.monitorEnabled === void 0 || e.monitorEnabled === "") && delete e.monitorEnabled;
            const t = yield Ue(e);
            q.value = t.data.items, x.total = t.data.totalCount;
          } finally {
            M.value = false;
          }
        });
      }
      function oe() {
        var _a;
        (_a = L.value) == null ? void 0 : _a.resetFields(), p.keyword = "", p.status = "", p.monitorEnabled = void 0, p.skipCount = 1, x.currentPage = 1, r();
      }
      function re(e) {
        p.maxResultCount = e, x.pageSize = e, r();
      }
      function de(e) {
        p.skipCount = e, x.currentPage = e, r();
      }
      const X = [
        "Stopped",
        "Starting",
        "Running",
        "Stopping",
        "Paused"
      ];
      function B(e) {
        return X.includes(e.lastKnownStatus);
      }
      function ue(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && !B(e);
      }
      function Y(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Stopped" || e.lastKnownStatus === "Paused");
      }
      function Z(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Running" || e.lastKnownStatus === "Paused");
      }
      function w(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Running" || e.lastKnownStatus === "Paused");
      }
      function ee(e) {
        var _a;
        return !!((_a = c.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Stopped" || e.lastKnownStatus === "Running" || e.lastKnownStatus === "Paused");
      }
      function ae(e) {
        return e.deployMode === "WebDirectory" ? true : !B(e);
      }
      function te(e = "\u65B0\u589E", t) {
        var _a, _b, _c, _d, _e2, _f, _g, _h, _i, _j, _k, _l, _m, _n, _o;
        const s = e === "\u7F16\u8F91" && t != null && X.includes(t.lastKnownStatus), _ = {
          serviceName: (_a = t == null ? void 0 : t.serviceName) != null ? _a : "",
          deployMode: (_b = t == null ? void 0 : t.deployMode) != null ? _b : "WindowsService",
          displayName: (_c = t == null ? void 0 : t.displayName) != null ? _c : "",
          description: (_d = t == null ? void 0 : t.description) != null ? _d : "",
          workDirectory: (_e2 = t == null ? void 0 : t.workDirectory) != null ? _e2 : "",
          executablePath: (_f = t == null ? void 0 : t.executablePath) != null ? _f : "",
          arguments: (_g = t == null ? void 0 : t.arguments) != null ? _g : "",
          stdoutLogPath: (_h = t == null ? void 0 : t.stdoutLogPath) != null ? _h : "",
          stderrLogPath: (_i = t == null ? void 0 : t.stderrLogPath) != null ? _i : "",
          preservePatterns: ((_j = t == null ? void 0 : t.preservePatterns) == null ? void 0 : _j.length) ? [
            ...t.preservePatterns
          ] : [
            ...Fe
          ],
          stopTimeoutSeconds: (_k = t == null ? void 0 : t.stopTimeoutSeconds) != null ? _k : 30,
          healthCheckSeconds: (_l = t == null ? void 0 : t.healthCheckSeconds) != null ? _l : 15,
          autoRollbackOnFail: (_m = t == null ? void 0 : t.autoRollbackOnFail) != null ? _m : true,
          monitorEnabled: (_n = t == null ? void 0 : t.monitorEnabled) != null ? _n : true,
          currentVersion: (_o = t == null ? void 0 : t.currentVersion) != null ? _o : ""
        };
        Ve({
          title: `${e}\u6258\u7BA1\u670D\u52A1`,
          props: {
            formInline: _,
            disableServiceName: s,
            serviceId: t == null ? void 0 : t.id
          },
          width: "780px",
          draggable: true,
          fullscreen: De(),
          fullscreenIcon: true,
          closeOnClickModal: false,
          contentRenderer: () => Me(ze, {
            ref: O,
            formInline: _,
            disableServiceName: s,
            serviceId: t == null ? void 0 : t.id
          }),
          beforeSure: (R, { options: y }) => {
            var _a2;
            const $ = (_a2 = O.value) == null ? void 0 : _a2.getRef(), S = y.props.formInline;
            $ == null ? void 0 : $.validate((U) => __async(this, null, function* () {
              if (U) try {
                e === "\u65B0\u589E" ? (yield Le(S), D(`\u6258\u7BA1\u670D\u52A1\u300C${S.displayName}\u300D\u5DF2\u521B\u5EFA`, {
                  type: "success"
                })) : t && (yield Oe(t.id, S), D(`\u6258\u7BA1\u670D\u52A1\u300C${S.displayName}\u300D\u5DF2\u66F4\u65B0`, {
                  type: "success"
                })), R(), r();
              } catch (e2) {
              }
            }));
          }
        });
      }
      function P(e, t, s, _, R = "warning") {
        return __async(this, null, function* () {
          if (_) try {
            yield ne.confirm(_, `\u786E\u8BA4${t}`, {
              confirmButtonText: `\u786E\u8BA4${t}`,
              cancelButtonText: "\u53D6\u6D88",
              type: R
            });
          } catch (e2) {
            return;
          }
          m.value[e.id] = true;
          try {
            const y = yield s();
            D(y.data.message || `${t}\u5B8C\u6210`, {
              type: y.data.isSuccess ? "success" : "error"
            }), yield r();
          } catch (e2) {
          } finally {
            m.value[e.id] = false;
          }
        });
      }
      function ce(e) {
        Q.value = {
          id: e.id,
          serviceName: e.serviceName,
          displayName: e.displayName
        }, z.value = true;
      }
      function pe(e) {
        j.value = {
          id: e.id,
          serviceName: e.serviceName,
          deployMode: e.deployMode,
          displayName: e.displayName,
          currentVersion: e.currentVersion,
          preservePatterns: e.preservePatterns,
          autoRollbackOnFail: e.autoRollbackOnFail,
          stopTimeoutSeconds: e.stopTimeoutSeconds,
          healthCheckSeconds: e.healthCheckSeconds
        }, K.value = true;
      }
      function me(e) {
        G.value = {
          id: e.id,
          serviceName: e.serviceName,
          displayName: e.displayName,
          currentVersion: e.currentVersion
        }, W.value = true;
      }
      function ve(e) {
        H.value = {
          id: e.id,
          serviceName: e.serviceName,
          displayName: e.displayName
        }, A.value = true;
      }
      function fe(e) {
        P(e, "\u5B89\u88C5\u670D\u52A1", () => qe(e.id), `\u786E\u5B9A\u5C06\u300C${e.serviceName}\u300D\u901A\u8FC7 NSSM \u6CE8\u518C\u4E3A Windows \u670D\u52A1\u5417\uFF1F`, "warning");
      }
      function ye(e) {
        P(e, "\u542F\u52A8\u670D\u52A1", () => Xe(e.id));
      }
      function ge(e) {
        P(e, "\u505C\u6B62\u670D\u52A1", () => Qe(e.id), `\u786E\u5B9A\u505C\u6B62\u8FD0\u884C\u4E2D\u7684\u670D\u52A1\u300C${e.serviceName}\u300D\u5417\uFF1F`, "warning");
      }
      function be(e) {
        P(e, "\u91CD\u542F\u670D\u52A1", () => je(e.id), `\u786E\u5B9A\u91CD\u542F\u670D\u52A1\u300C${e.serviceName}\u300D\u5417\uFF1F`, "warning");
      }
      function ke(e) {
        P(e, "\u5378\u8F7D\u670D\u52A1", () => Ge(e.id), `\u9AD8\u98CE\u9669\u64CD\u4F5C\uFF1A\u786E\u5B9A\u4ECE Windows \u670D\u52A1\u7BA1\u7406\u5668\u4E2D\u5378\u8F7D\u300C${e.serviceName}\u300D\u5417\uFF1F\u6B64\u64CD\u4F5C\u4E0D\u4F1A\u5220\u9664\u7A0B\u5E8F\u76EE\u5F55\u6587\u4EF6\u3002`, "error");
      }
      function _e(e) {
        return __async(this, null, function* () {
          var _a, _b;
          m.value[e.id] = true;
          try {
            const t = yield He(e.id), s = (_b = (_a = I[t.data.lastKnownStatus]) == null ? void 0 : _a.label) != null ? _b : t.data.lastKnownStatus;
            D(`\u300C${e.serviceName}\u300D\u6700\u65B0\u72B6\u6001\uFF1A${s}`, {
              type: "info"
            }), yield r();
          } finally {
            m.value[e.id] = false;
          }
        });
      }
      function Se(e) {
        return __async(this, null, function* () {
          try {
            yield ne.confirm(`\u786E\u5B9A\u5220\u9664\u6258\u7BA1\u670D\u52A1\u8BB0\u5F55\u300C${e.serviceName}\u300D\u5417\uFF1F\uFF08\u4E0D\u4F1A\u81EA\u52A8\u5378\u8F7D Windows \u670D\u52A1\uFF0C\u8BF7\u5148\u786E\u8BA4\u5DF2\u505C\u6B62\u5E76\u5378\u8F7D\uFF09`, "\u786E\u8BA4\u5220\u9664", {
              confirmButtonText: "\u5220\u9664",
              cancelButtonText: "\u53D6\u6D88",
              type: "error"
            });
          } catch (e2) {
            return;
          }
          m.value[e.id] = true;
          try {
            yield Je(e.id), D(`\u5DF2\u5220\u9664\u300C${e.serviceName}\u300D`, {
              type: "success"
            }), yield r();
          } catch (e2) {
          } finally {
            m.value[e.id] = false;
          }
        });
      }
      return xe(() => {
        J(), r();
      }), (e, t) => {
        const s = g("el-button"), _ = g("el-alert"), R = g("el-input"), y = g("el-form-item"), $ = g("el-option"), S = g("el-select"), U = g("el-form"), T = g("el-tag"), he = g("pure-table");
        return u(), b("div", Ze, [
          c.value ? (u(), h(_, {
            key: 0,
            type: c.value.isAvailable ? "success" : "error",
            "show-icon": "",
            closable: false,
            class: "mb-3"
          }, {
            title: l(() => [
              k("div", we, [
                k("span", null, [
                  c.value.isAvailable ? (u(), b(C, {
                    key: 0
                  }, [
                    i(" NSSM \u8FD0\u884C\u73AF\u5883\u5C31\u7EEA \xB7 \u7248\u672C " + f(c.value.version || "unknown") + " \xB7 \u6765\u6E90\uFF1A" + f(c.value.source), 1)
                  ], 64)) : (u(), b(C, {
                    key: 1
                  }, [
                    i(" \u672A\u63A2\u6D4B\u5230 NSSM \u53EF\u6267\u884C\u6587\u4EF6\uFF0C\u5F53\u524D\u65E0\u6CD5\u6267\u884C\u5B89\u88C5 / \u542F\u505C / \u5378\u8F7D\u63A7\u5236\u64CD\u4F5C ")
                  ], 64))
                ]),
                n(s, {
                  size: "small",
                  link: "",
                  type: "primary",
                  loading: E.value,
                  onClick: J
                }, {
                  default: l(() => [
                    i(" \u91CD\u65B0\u63A2\u6D4B ")
                  ]),
                  _: 1
                }, 8, [
                  "loading"
                ])
              ])
            ]),
            default: l(() => [
              k("div", ea, [
                c.value.isAvailable ? (u(), b(C, {
                  key: 0
                }, [
                  i(" \u8DEF\u5F84\uFF1A"),
                  k("code", aa, f(c.value.resolvedPath), 1)
                ], 64)) : (u(), b(C, {
                  key: 1
                }, [
                  i(f(c.value.message), 1)
                ], 64))
              ])
            ]),
            _: 1
          }, 8, [
            "type"
          ])) : V("", true),
          n(U, {
            ref_key: "searchFormRef",
            ref: L,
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
                  n(R, {
                    modelValue: p.keyword,
                    "onUpdate:modelValue": t[0] || (t[0] = (o) => p.keyword = o),
                    placeholder: "\u670D\u52A1\u540D / \u5C55\u793A\u540D / \u76EE\u5F55",
                    clearable: "",
                    class: "!w-[220px]",
                    onKeyup: Pe(r, [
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
                    "onUpdate:modelValue": t[1] || (t[1] = (o) => p.status = o),
                    placeholder: "\u5168\u90E8\u72B6\u6001",
                    clearable: "",
                    class: "!w-[140px]"
                  }, {
                    default: l(() => [
                      (u(), b(C, null, Re(ie, (o) => n($, {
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
                    "onUpdate:modelValue": t[2] || (t[2] = (o) => p.monitorEnabled = o),
                    placeholder: "\u5168\u90E8",
                    clearable: "",
                    class: "!w-[110px]"
                  }, {
                    default: l(() => [
                      n($, {
                        label: "\u5DF2\u5F00\u542F",
                        value: true
                      }),
                      n($, {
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
                  n(s, {
                    type: "primary",
                    icon: N(F)("ri:search-line"),
                    loading: M.value,
                    onClick: r
                  }, {
                    default: l(() => [
                      i(" \u641C\u7D22 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ]),
                  n(s, {
                    icon: N(F)(N(Te)),
                    onClick: oe
                  }, {
                    default: l(() => [
                      i(" \u91CD\u7F6E ")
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
          n(N(Ee), {
            title: "\u6258\u7BA1\u670D\u52A1\u5217\u8868",
            columns: se,
            onRefresh: r
          }, {
            buttons: l(() => [
              n(s, {
                type: "primary",
                icon: N(F)(N(Ye)),
                onClick: t[3] || (t[3] = (o) => te("\u65B0\u589E"))
              }, {
                default: l(() => [
                  i(" \u65B0\u589E\u6258\u7BA1\u670D\u52A1 ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ])
            ]),
            default: l(({ size: o, dynamicColumns: Ce }) => [
              n(he, {
                "row-key": "id",
                adaptive: "",
                adaptiveConfig: {
                  offsetBottom: 108
                },
                "align-whole": "left",
                "table-layout": "auto",
                loading: M.value,
                size: o,
                data: q.value,
                columns: Ce,
                pagination: x,
                paginationSmall: o === "small",
                "header-cell-style": {
                  background: "var(--el-fill-color-light)",
                  color: "var(--el-text-color-primary)"
                },
                onPageSizeChange: re,
                onPageCurrentChange: de
              }, {
                serviceName: l(({ row: a }) => [
                  k("div", ta, [
                    k("span", la, f(a.serviceName), 1),
                    a.deployMode === "WebDirectory" ? (u(), h(T, {
                      key: 0,
                      size: "small",
                      type: "primary",
                      effect: "plain"
                    }, {
                      default: l(() => [
                        i(" Web\u76EE\u5F55 ")
                      ]),
                      _: 1
                    })) : V("", true)
                  ]),
                  a.description ? (u(), b("div", na, f(a.description), 1)) : V("", true)
                ]),
                status: l(({ row: a }) => {
                  var _a, _b;
                  return [
                    a.deployMode === "WebDirectory" ? (u(), h(T, {
                      key: 0,
                      type: "primary",
                      effect: "light",
                      size: "small"
                    }, {
                      default: l(() => [
                        i(" \u76EE\u5F55\u53D1\u5E03 ")
                      ]),
                      _: 1
                    })) : (u(), h(T, {
                      key: 1,
                      type: (_b = (_a = I[a.lastKnownStatus]) == null ? void 0 : _a.type) != null ? _b : "info",
                      size: "small"
                    }, {
                      default: l(() => {
                        var _a2, _b2;
                        return [
                          i(f((_b2 = (_a2 = I[a.lastKnownStatus]) == null ? void 0 : _a2.label) != null ? _b2 : a.lastKnownStatus), 1)
                        ];
                      }),
                      _: 2
                    }, 1032, [
                      "type"
                    ]))
                  ];
                }),
                currentVersion: l(({ row: a }) => [
                  a.currentVersion ? (u(), h(T, {
                    key: 0,
                    size: "small",
                    effect: "plain"
                  }, {
                    default: l(() => [
                      i(f(a.currentVersion), 1)
                    ]),
                    _: 2
                  }, 1024)) : (u(), b("span", ia, "-"))
                ]),
                lastCheckTime: l(({ row: a }) => [
                  k("span", sa, f(a.lastCheckTime || "\u5C1A\u672A\u5DE1\u68C0"), 1)
                ]),
                operation: l(({ row: a }) => [
                  k("div", oa, [
                    a.deployMode !== "WebDirectory" ? (u(), b(C, {
                      key: 0
                    }, [
                      n(s, {
                        link: "",
                        type: "primary",
                        size: "small",
                        loading: m.value[a.id],
                        disabled: !ue(a),
                        title: B(a) ? "\u670D\u52A1\u5DF2\u5B89\u88C5" : "\u6CE8\u518C\u4E3A Windows \u670D\u52A1",
                        onClick: (v) => fe(a)
                      }, {
                        default: l(() => [
                          i(" \u5B89\u88C5 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(s, {
                        link: "",
                        type: "success",
                        size: "small",
                        loading: m.value[a.id],
                        disabled: !Y(a),
                        title: Y(a) ? "\u542F\u52A8\u670D\u52A1" : "\u4EC5\u5DF2\u5B89\u88C5\u4E14\u5DF2\u505C\u6B62/\u6682\u505C\u7684\u670D\u52A1\u53EF\u542F\u52A8",
                        onClick: (v) => ye(a)
                      }, {
                        default: l(() => [
                          i(" \u542F\u52A8 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(s, {
                        link: "",
                        type: "warning",
                        size: "small",
                        loading: m.value[a.id],
                        disabled: !Z(a),
                        title: Z(a) ? "\u505C\u6B62\u670D\u52A1" : "\u4EC5\u8FD0\u884C\u4E2D\u6216\u5DF2\u6682\u505C\u7684\u670D\u52A1\u53EF\u505C\u6B62",
                        onClick: (v) => ge(a)
                      }, {
                        default: l(() => [
                          i(" \u505C\u6B62 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(s, {
                        link: "",
                        type: "primary",
                        size: "small",
                        loading: m.value[a.id],
                        disabled: !w(a),
                        title: w(a) ? "\u91CD\u542F\u670D\u52A1" : "\u4EC5\u8FD0\u884C\u4E2D\u6216\u5DF2\u6682\u505C\u7684\u670D\u52A1\u53EF\u91CD\u542F",
                        onClick: (v) => be(a)
                      }, {
                        default: l(() => [
                          i(" \u91CD\u542F ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(s, {
                        link: "",
                        type: "danger",
                        size: "small",
                        loading: m.value[a.id],
                        disabled: !ee(a),
                        title: ee(a) ? "\u5378\u8F7D Windows \u670D\u52A1" : "\u4EC5\u5DF2\u5B89\u88C5\u7684\u670D\u52A1\u53EF\u5378\u8F7D",
                        onClick: (v) => ke(a)
                      }, {
                        default: l(() => [
                          i(" \u5378\u8F7D ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "title",
                        "onClick"
                      ]),
                      n(s, {
                        link: "",
                        type: "info",
                        size: "small",
                        loading: m.value[a.id],
                        onClick: (v) => _e(a)
                      }, {
                        default: l(() => [
                          i(" \u5237\u65B0\u72B6\u6001 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "onClick"
                      ])
                    ], 64)) : V("", true),
                    n(s, {
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: (v) => ce(a)
                    }, {
                      default: l(() => [
                        i(f(a.deployMode === "WebDirectory" ? "\u76EE\u5F55\u6587\u4EF6" : "\u914D\u7F6E\u7BA1\u7406"), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    n(s, {
                      link: "",
                      type: "success",
                      size: "small",
                      onClick: (v) => pe(a)
                    }, {
                      default: l(() => [
                        i(f(a.deployMode === "WebDirectory" ? "\u53D1\u5E03" : "\u5347\u7EA7"), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    n(s, {
                      link: "",
                      type: "warning",
                      size: "small",
                      onClick: (v) => me(a)
                    }, {
                      default: l(() => [
                        i(" \u5907\u4EFD\u56DE\u6EDA ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    a.deployMode !== "WebDirectory" ? (u(), h(s, {
                      key: 1,
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: (v) => ve(a)
                    }, {
                      default: l(() => [
                        i(" \u5B9E\u65F6\u65E5\u5FD7 ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ])) : V("", true),
                    n(s, {
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: (v) => te("\u7F16\u8F91", a)
                    }, {
                      default: l(() => [
                        i(" \u7F16\u8F91 ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    n(s, {
                      link: "",
                      type: "danger",
                      size: "small",
                      loading: m.value[a.id],
                      disabled: !ae(a),
                      title: ae(a) ? "\u5220\u9664\u6258\u7BA1\u8BB0\u5F55" : "\u8BF7\u5148\u5378\u8F7D Windows \u670D\u52A1\u540E\u518D\u5220\u9664\u8BB0\u5F55",
                      onClick: (v) => Se(a)
                    }, {
                      default: l(() => [
                        i(" \u5220\u9664 ")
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
          n(Ke, {
            visible: z.value,
            "onUpdate:visible": t[4] || (t[4] = (o) => z.value = o),
            service: Q.value,
            onRestarted: r
          }, null, 8, [
            "visible",
            "service"
          ]),
          n(We, {
            visible: K.value,
            "onUpdate:visible": t[5] || (t[5] = (o) => K.value = o),
            service: j.value,
            onCompleted: r,
            onPreserveUpdated: r
          }, null, 8, [
            "visible",
            "service"
          ]),
          n(Ae, {
            visible: W.value,
            "onUpdate:visible": t[6] || (t[6] = (o) => W.value = o),
            service: G.value,
            onCompleted: r
          }, null, 8, [
            "visible",
            "service"
          ]),
          n(Ie, {
            visible: A.value,
            "onUpdate:visible": t[7] || (t[7] = (o) => A.value = o),
            service: H.value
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
  Pa as default
};
