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
    var step = (x2) => x2.done ? resolve(x2.value) : Promise.resolve(x2.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as De, q as u, y as ie, A as Ve, r as h, o as c, c as g, h as b, i as l, f as k, Q as x, g as s, U as f, b as i, V as N, aQ as Re, R as ze, e as M, a4 as Ee, aS as Ae, ad as Ke, al as Be, aA as $, aP as se, __tla as __tla_0 } from "./index-BcuqSTbG.js";
import { R as Ie, P as Ue, __tla as __tla_1 } from "./refresh-CoCVpmvB.js";
import { u as B, __tla as __tla_2 } from "./hooks-CTm_qQ5H.js";
import We, { __tla as __tla_3 } from "./form-BqyOhldB.js";
import { _ as Fe, __tla as __tla_4 } from "./BootstrapServiceDrawer.vue_vue_type_script_setup_true_lang-gQ-V81F5.js";
import { _ as Le, __tla as __tla_5 } from "./ConfigDrawer.vue_vue_type_script_setup_true_lang-nzI8akbS.js";
import { _ as Oe, __tla as __tla_6 } from "./UpgradeDrawer.vue_vue_type_script_setup_true_lang-Lobpg4gL.js";
import { _ as He, __tla as __tla_7 } from "./BackupRollbackDrawer.vue_vue_type_script_setup_true_lang-B4TQMh47.js";
import { _ as qe, __tla as __tla_8 } from "./LogViewerDrawer.vue_vue_type_script_setup_true_lang-B5IZV03G.js";
import { g as Qe, a as je, D as Ge, c as Je, u as Xe, i as Ye, s as Ze, r as we, b as ea, d as aa, e as ta, f as la, h as na, __tla as __tla_9 } from "./service-D51CG3Ye.js";
import { c as ia, __tla as __tla_10 } from "./monitor-B48S6hj3.js";
import { A as sa } from "./add-circle-line-Cw_F_RXn.js";
import "./sortable.esm-DI2ApVGn.js";
import { __tla as __tla_11 } from "./epTheme-DhxRwJLO.js";
import { __tla as __tla_12 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-_vzUnGHL.js";
import { __tla as __tla_13 } from "./config-DFZwm2OB.js";
import { __tla as __tla_14 } from "./HostPathPickerDialog.vue_vue_type_script_setup_true_lang-BQa_TYPP.js";
import { __tla as __tla_15 } from "./ConfigDiffDialog-Db7RH2cR.js";
import { __tla as __tla_16 } from "./upgrade-bZB2nch3.js";
let Ba;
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
  let oa, ra, ca, da, ua, pa, ma, va, fa, ya;
  oa = {
    class: "main"
  };
  ra = {
    class: "flex flex-wrap items-center justify-between gap-2 w-full"
  };
  ca = {
    class: "text-xs mt-1 break-all"
  };
  da = {
    class: "font-mono"
  };
  ua = {
    class: "flex items-center gap-1.5"
  };
  pa = {
    class: "font-mono font-medium"
  };
  ma = {
    key: 0,
    class: "text-xs text-gray-400 truncate"
  };
  va = {
    key: 1,
    class: "text-gray-400"
  };
  fa = {
    class: "text-xs text-gray-500"
  };
  ya = {
    class: "flex flex-wrap items-center gap-1"
  };
  Ba = De({
    name: "KeeperServices",
    __name: "index",
    setup(ha) {
      const Q = u(), j = u(), E = u(false), I = u(false), p = u(null), U = u([]), r = u({}), W = u(false), A = u(false), F = u(null), P = u(false), D = u(null), L = u(false), G = u(null), O = u(false), J = u(null), m = ie({
        keyword: "",
        status: "",
        monitorEnabled: void 0,
        skipCount: 1,
        maxResultCount: 15
      }), V = ie({
        total: 0,
        pageSize: 15,
        currentPage: 1,
        background: true
      }), H = {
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
          width: 560,
          slot: "operation"
        }
      ];
      function X() {
        return __async(this, null, function* () {
          I.value = true;
          try {
            const e = yield Qe();
            p.value = e.data;
          } catch (e) {
          } finally {
            I.value = false;
          }
        });
      }
      function d() {
        return __async(this, null, function* () {
          E.value = true;
          try {
            const e = __spreadValues({}, Ee(m));
            e.keyword || delete e.keyword, e.status || delete e.status, (e.monitorEnabled === void 0 || e.monitorEnabled === "") && delete e.monitorEnabled;
            const a = yield je(e);
            U.value = a.data.items, V.total = a.data.totalCount;
          } catch (e) {
          } finally {
            E.value = false;
          }
        });
      }
      function ce() {
        var _a;
        (_a = Q.value) == null ? void 0 : _a.resetFields(), m.keyword = "", m.status = "", m.monitorEnabled = void 0, m.skipCount = 1, V.currentPage = 1, d();
      }
      function de(e) {
        m.maxResultCount = e, V.pageSize = e, d();
      }
      function ue(e) {
        m.skipCount = e, V.currentPage = e, d();
      }
      const Y = [
        "Stopped",
        "Starting",
        "Running",
        "Stopping",
        "Paused"
      ];
      function R(e) {
        return Y.includes(e.lastKnownStatus);
      }
      function pe(e) {
        var _a;
        return !!((_a = p.value) == null ? void 0 : _a.isAvailable) && !R(e);
      }
      function Z(e) {
        var _a;
        return !!((_a = p.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Stopped" || e.lastKnownStatus === "Paused");
      }
      function w(e) {
        var _a;
        return !!((_a = p.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Running" || e.lastKnownStatus === "Paused");
      }
      function ee(e) {
        var _a;
        return !!((_a = p.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Running" || e.lastKnownStatus === "Paused");
      }
      function ae(e) {
        var _a;
        return !!((_a = p.value) == null ? void 0 : _a.isAvailable) && (e.lastKnownStatus === "Stopped" || e.lastKnownStatus === "Running" || e.lastKnownStatus === "Paused");
      }
      function me(e) {
        var _a;
        return e.deployMode !== "WebDirectory" && !!((_a = p.value) == null ? void 0 : _a.isAvailable) && R(e);
      }
      function ve(e) {
        return !!(e.healthCheckType && e.healthCheckType !== "None");
      }
      function te(e) {
        return e.deployMode === "WebDirectory" ? true : !R(e);
      }
      function le(e = "\u65B0\u589E", a) {
        var _a, _b, _c, _d, _e2, _f, _g, _h, _i, _j, _k, _l, _m, _n, _o, _p, _q, _r, _s, _t, _u, _v, _w, _x, _y, _z, _A;
        const n = e === "\u7F16\u8F91" && a != null && Y.includes(a.lastKnownStatus), S = {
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
            ...Ge
          ],
          stopTimeoutSeconds: (_k = a == null ? void 0 : a.stopTimeoutSeconds) != null ? _k : 30,
          healthCheckSeconds: (_l = a == null ? void 0 : a.healthCheckSeconds) != null ? _l : 15,
          autoRollbackOnFail: (_m = a == null ? void 0 : a.autoRollbackOnFail) != null ? _m : true,
          monitorEnabled: (_n = a == null ? void 0 : a.monitorEnabled) != null ? _n : true,
          healthCheckType: (_o = a == null ? void 0 : a.healthCheckType) != null ? _o : "None",
          healthCheckUrl: (_p = a == null ? void 0 : a.healthCheckUrl) != null ? _p : "",
          healthCheckTcpHost: (_q = a == null ? void 0 : a.healthCheckTcpHost) != null ? _q : "127.0.0.1",
          healthCheckTcpPort: (_r = a == null ? void 0 : a.healthCheckTcpPort) != null ? _r : null,
          healthCheckTimeoutSeconds: (_s = a == null ? void 0 : a.healthCheckTimeoutSeconds) != null ? _s : 5,
          healthCheckExpectedStatusCode: (_t = a == null ? void 0 : a.healthCheckExpectedStatusCode) != null ? _t : null,
          maxBackupsToKeep: (_u = a == null ? void 0 : a.maxBackupsToKeep) != null ? _u : null,
          environmentVariables: ((_v = a == null ? void 0 : a.environmentVariables) == null ? void 0 : _v.length) ? a.environmentVariables.map((C) => __spreadValues({}, C)) : [],
          startMode: (_w = a == null ? void 0 : a.startMode) != null ? _w : "Auto",
          restartDelayMs: (_x = a == null ? void 0 : a.restartDelayMs) != null ? _x : 5e3,
          throttleSeconds: (_y = a == null ? void 0 : a.throttleSeconds) != null ? _y : 15,
          exitAction: (_z = a == null ? void 0 : a.exitAction) != null ? _z : "Restart",
          currentVersion: (_A = a == null ? void 0 : a.currentVersion) != null ? _A : ""
        };
        Ae({
          title: `${e}\u6258\u7BA1\u670D\u52A1`,
          props: {
            formInline: S,
            disableServiceName: n,
            serviceId: a == null ? void 0 : a.id
          },
          width: "780px",
          draggable: true,
          fullscreen: Ke(),
          fullscreenIcon: true,
          closeOnClickModal: false,
          contentRenderer: () => Be(We, {
            ref: j,
            formInline: S,
            disableServiceName: n,
            serviceId: a == null ? void 0 : a.id
          }),
          beforeSure: (C, { options: y }) => {
            var _a2;
            const z = (_a2 = j.value) == null ? void 0 : _a2.getRef(), _ = y.props.formInline;
            z == null ? void 0 : z.validate((q) => __async(this, null, function* () {
              if (q) try {
                e === "\u65B0\u589E" ? (yield Je(_), $(`\u6258\u7BA1\u670D\u52A1\u300C${_.displayName}\u300D\u5DF2\u521B\u5EFA`, {
                  type: "success"
                })) : a && (yield Xe(a.id, _), $(`\u6258\u7BA1\u670D\u52A1\u300C${_.displayName}\u300D\u5DF2\u66F4\u65B0`, {
                  type: "success"
                })), C(), d();
              } catch (e2) {
              }
            }));
          }
        });
      }
      function T(e, a, n, S, C = "warning") {
        return __async(this, null, function* () {
          if (S) try {
            yield se.confirm(S, `\u786E\u8BA4${a}`, {
              confirmButtonText: `\u786E\u8BA4${a}`,
              cancelButtonText: "\u53D6\u6D88",
              type: C
            });
          } catch (e2) {
            return;
          }
          r.value[e.id] = true;
          try {
            const y = yield n();
            $(y.data.message || `${a}\u5B8C\u6210`, {
              type: y.data.isSuccess ? "success" : "error"
            }), yield d();
          } catch (e2) {
          } finally {
            r.value[e.id] = false;
          }
        });
      }
      function ne(e, a, n = false) {
        F.value = {
          id: e.id,
          serviceName: e.serviceName,
          deployMode: e.deployMode,
          displayName: e.displayName,
          initialFilePath: a,
          autoDiffNew: n
        }, A.value = true;
      }
      function fe(e) {
        var _a, _b, _c;
        const a = U.value.find((n) => n.id === e.serviceId);
        if (!a) {
          F.value = {
            id: e.serviceId,
            serviceName: ((_a = D.value) == null ? void 0 : _a.serviceName) || "",
            deployMode: (_b = D.value) == null ? void 0 : _b.deployMode,
            displayName: (_c = D.value) == null ? void 0 : _c.displayName,
            initialFilePath: e.relativePath,
            autoDiffNew: true
          }, P.value = false, A.value = true;
          return;
        }
        P.value = false, ne(a, e.relativePath, true);
      }
      function ye(e) {
        D.value = {
          id: e.id,
          serviceName: e.serviceName,
          deployMode: e.deployMode,
          displayName: e.displayName,
          currentVersion: e.currentVersion,
          preservePatterns: e.preservePatterns,
          autoRollbackOnFail: e.autoRollbackOnFail,
          stopTimeoutSeconds: e.stopTimeoutSeconds,
          healthCheckSeconds: e.healthCheckSeconds,
          healthCheckType: e.healthCheckType
        }, P.value = true;
      }
      function he(e) {
        G.value = {
          id: e.id,
          serviceName: e.serviceName,
          deployMode: e.deployMode,
          displayName: e.displayName,
          currentVersion: e.currentVersion,
          healthCheckType: e.healthCheckType,
          healthCheckSeconds: e.healthCheckSeconds
        }, L.value = true;
      }
      function ge(e) {
        J.value = {
          id: e.id,
          serviceName: e.serviceName,
          displayName: e.displayName
        }, O.value = true;
      }
      function be(e) {
        T(e, "\u5B89\u88C5\u670D\u52A1", () => Ye(e.id), `\u786E\u5B9A\u5C06\u300C${e.serviceName}\u300D\u901A\u8FC7 NSSM \u6CE8\u518C\u4E3A Windows \u670D\u52A1\u5417\uFF1F`, "warning");
      }
      function ke(e) {
        T(e, "\u542F\u52A8\u670D\u52A1", () => na(e.id));
      }
      function Se(e) {
        T(e, "\u505C\u6B62\u670D\u52A1", () => Ze(e.id), `\u786E\u5B9A\u505C\u6B62\u8FD0\u884C\u4E2D\u7684\u670D\u52A1\u300C${e.serviceName}\u300D\u5417\uFF1F`, "warning");
      }
      function Ce(e) {
        T(e, "\u91CD\u542F\u670D\u52A1", () => we(e.id), `\u786E\u5B9A\u91CD\u542F\u670D\u52A1\u300C${e.serviceName}\u300D\u5417\uFF1F`, "warning");
      }
      function _e(e) {
        T(e, "\u5378\u8F7D\u670D\u52A1", () => ea(e.id), `\u9AD8\u98CE\u9669\u64CD\u4F5C\uFF1A\u786E\u5B9A\u4ECE Windows \u670D\u52A1\u7BA1\u7406\u5668\u4E2D\u5378\u8F7D\u300C${e.serviceName}\u300D\u5417\uFF1F\u6B64\u64CD\u4F5C\u4E0D\u4F1A\u5220\u9664\u7A0B\u5E8F\u76EE\u5F55\u6587\u4EF6\u3002`, "error");
      }
      function Ne(e) {
        T(e, "\u540C\u6B65 NSSM \u914D\u7F6E", () => aa(e.id), `\u786E\u5B9A\u5C06\u300C${e.serviceName}\u300D\u5F53\u524D\u7684\u542F\u52A8\u53C2\u6570\u3001\u73AF\u5883\u53D8\u91CF\u3001\u542F\u52A8\u7C7B\u578B\u4E0E\u91CD\u542F\u9000\u907F\u7B56\u7565\u540C\u6B65\u81F3 NSSM \u5417\uFF1F\u540C\u6B65\u5B8C\u6210\u540E\u9700\u91CD\u542F\u670D\u52A1\u751F\u6548\u3002`, "warning");
      }
      function Me(e) {
        return __async(this, null, function* () {
          r.value[e.id] = true;
          try {
            const n = (yield ia(e.id)).data;
            $(`\u300C${e.serviceName}\u300D\u63A2\u6D3B${n.isHealthy ? "\u6B63\u5E38" : "\u5F02\u5E38"}\uFF08${n.latencyMs}ms\uFF09\uFF1A${n.message}`, {
              type: n.isHealthy ? "success" : "error"
            });
          } catch (e2) {
          } finally {
            r.value[e.id] = false;
          }
        });
      }
      function Te(e) {
        return __async(this, null, function* () {
          var _a, _b;
          r.value[e.id] = true;
          try {
            const a = yield ta(e.id), n = (_b = (_a = H[a.data.lastKnownStatus]) == null ? void 0 : _a.label) != null ? _b : a.data.lastKnownStatus;
            $(`\u300C${e.serviceName}\u300D\u6700\u65B0\u72B6\u6001\uFF1A${n}`, {
              type: "info"
            }), yield d();
          } catch (e2) {
          } finally {
            r.value[e.id] = false;
          }
        });
      }
      function xe(e) {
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
          r.value[e.id] = true;
          try {
            yield la(e.id), $(`\u5DF2\u5220\u9664\u300C${e.serviceName}\u300D`, {
              type: "success"
            }), yield d();
          } catch (e2) {
          } finally {
            r.value[e.id] = false;
          }
        });
      }
      return Ve(() => {
        X(), d();
      }), (e, a) => {
        const n = h("el-button"), S = h("el-alert"), C = h("el-input"), y = h("el-form-item"), z = h("el-option"), _ = h("el-select"), q = h("el-form"), K = h("el-tag"), $e = h("pure-table");
        return c(), g("div", oa, [
          p.value ? (c(), b(S, {
            key: 0,
            type: p.value.isAvailable ? "success" : "error",
            "show-icon": "",
            closable: false,
            class: "mb-3"
          }, {
            title: l(() => [
              k("div", ra, [
                k("span", null, [
                  p.value.isAvailable ? (c(), g(x, {
                    key: 0
                  }, [
                    s(" NSSM \u8FD0\u884C\u73AF\u5883\u5C31\u7EEA \xB7 \u7248\u672C " + f(p.value.version || "unknown") + " \xB7 \u6765\u6E90\uFF1A" + f(p.value.source), 1)
                  ], 64)) : (c(), g(x, {
                    key: 1
                  }, [
                    s(" \u672A\u63A2\u6D4B\u5230 NSSM \u53EF\u6267\u884C\u6587\u4EF6\uFF0C\u5F53\u524D\u65E0\u6CD5\u6267\u884C\u5B89\u88C5 / \u542F\u505C / \u5378\u8F7D\u63A7\u5236\u64CD\u4F5C ")
                  ], 64))
                ]),
                i(n, {
                  size: "small",
                  link: "",
                  type: "primary",
                  loading: I.value,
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
              k("div", ca, [
                p.value.isAvailable ? (c(), g(x, {
                  key: 0
                }, [
                  s(" \u8DEF\u5F84\uFF1A"),
                  k("code", da, f(p.value.resolvedPath), 1)
                ], 64)) : (c(), g(x, {
                  key: 1
                }, [
                  s(f(p.value.message), 1)
                ], 64))
              ])
            ]),
            _: 1
          }, 8, [
            "type"
          ])) : N("", true),
          i(q, {
            ref_key: "searchFormRef",
            ref: Q,
            inline: true,
            model: m,
            class: "search-form bg-bg_color w-[99/100] pl-6 pt-[12px] overflow-auto"
          }, {
            default: l(() => [
              i(y, {
                label: "\u5173\u952E\u8BCD",
                prop: "keyword"
              }, {
                default: l(() => [
                  i(C, {
                    modelValue: m.keyword,
                    "onUpdate:modelValue": a[0] || (a[0] = (o) => m.keyword = o),
                    placeholder: "\u670D\u52A1\u540D / \u5C55\u793A\u540D / \u76EE\u5F55",
                    clearable: "",
                    class: "!w-[220px]",
                    onKeyup: Re(d, [
                      "enter"
                    ])
                  }, null, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              i(y, {
                label: "\u670D\u52A1\u72B6\u6001",
                prop: "status"
              }, {
                default: l(() => [
                  i(_, {
                    modelValue: m.status,
                    "onUpdate:modelValue": a[1] || (a[1] = (o) => m.status = o),
                    placeholder: "\u5168\u90E8\u72B6\u6001",
                    clearable: "",
                    class: "!w-[140px]"
                  }, {
                    default: l(() => [
                      (c(), g(x, null, ze(oe, (o) => i(z, {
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
              i(y, {
                label: "\u5DE1\u68C0\u76D1\u63A7",
                prop: "monitorEnabled"
              }, {
                default: l(() => [
                  i(_, {
                    modelValue: m.monitorEnabled,
                    "onUpdate:modelValue": a[2] || (a[2] = (o) => m.monitorEnabled = o),
                    placeholder: "\u5168\u90E8",
                    clearable: "",
                    class: "!w-[110px]"
                  }, {
                    default: l(() => [
                      i(z, {
                        label: "\u5DF2\u5F00\u542F",
                        value: true
                      }),
                      i(z, {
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
              i(y, null, {
                default: l(() => [
                  i(n, {
                    type: "primary",
                    icon: M(B)("ri:search-line"),
                    loading: E.value,
                    onClick: d
                  }, {
                    default: l(() => [
                      s(" \u641C\u7D22 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ]),
                  i(n, {
                    icon: M(B)(M(Ie)),
                    onClick: ce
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
          i(M(Ue), {
            title: "\u6258\u7BA1\u670D\u52A1\u5217\u8868",
            columns: re,
            onRefresh: d
          }, {
            buttons: l(() => [
              i(n, {
                type: "success",
                plain: "",
                icon: M(B)("ri:file-zip-line"),
                onClick: a[3] || (a[3] = (o) => W.value = true)
              }, {
                default: l(() => [
                  s(" \u4E0A\u4F20\u538B\u7F29\u5305\u4E00\u952E\u5EFA\u670D ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ]),
              i(n, {
                type: "primary",
                icon: M(B)(M(sa)),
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
            default: l(({ size: o, dynamicColumns: Pe }) => [
              i($e, {
                "row-key": "id",
                adaptive: "",
                adaptiveConfig: {
                  offsetBottom: 108
                },
                "align-whole": "left",
                "table-layout": "auto",
                loading: E.value,
                size: o,
                data: U.value,
                columns: Pe,
                pagination: V,
                paginationSmall: o === "small",
                "header-cell-style": {
                  background: "var(--el-fill-color-light)",
                  color: "var(--el-text-color-primary)"
                },
                onPageSizeChange: de,
                onPageCurrentChange: ue
              }, {
                serviceName: l(({ row: t }) => [
                  k("div", ua, [
                    k("span", pa, f(t.serviceName), 1),
                    t.deployMode === "WebDirectory" ? (c(), b(K, {
                      key: 0,
                      size: "small",
                      type: "primary",
                      effect: "plain"
                    }, {
                      default: l(() => [
                        s(" Web\u76EE\u5F55 ")
                      ]),
                      _: 1
                    })) : N("", true)
                  ]),
                  t.description ? (c(), g("div", ma, f(t.description), 1)) : N("", true)
                ]),
                status: l(({ row: t }) => {
                  var _a, _b;
                  return [
                    t.deployMode === "WebDirectory" ? (c(), b(K, {
                      key: 0,
                      type: "primary",
                      effect: "light",
                      size: "small"
                    }, {
                      default: l(() => [
                        s(" \u76EE\u5F55\u53D1\u5E03 ")
                      ]),
                      _: 1
                    })) : (c(), b(K, {
                      key: 1,
                      type: (_b = (_a = H[t.lastKnownStatus]) == null ? void 0 : _a.type) != null ? _b : "info",
                      size: "small"
                    }, {
                      default: l(() => {
                        var _a2, _b2;
                        return [
                          s(f((_b2 = (_a2 = H[t.lastKnownStatus]) == null ? void 0 : _a2.label) != null ? _b2 : t.lastKnownStatus), 1)
                        ];
                      }),
                      _: 2
                    }, 1032, [
                      "type"
                    ]))
                  ];
                }),
                currentVersion: l(({ row: t }) => [
                  t.currentVersion ? (c(), b(K, {
                    key: 0,
                    size: "small",
                    effect: "plain"
                  }, {
                    default: l(() => [
                      s(f(t.currentVersion), 1)
                    ]),
                    _: 2
                  }, 1024)) : (c(), g("span", va, "-"))
                ]),
                lastCheckTime: l(({ row: t }) => [
                  k("span", fa, f(t.lastCheckTime || "\u5C1A\u672A\u5DE1\u68C0"), 1)
                ]),
                operation: l(({ row: t }) => [
                  k("div", ya, [
                    t.deployMode !== "WebDirectory" ? (c(), g(x, {
                      key: 0
                    }, [
                      i(n, {
                        link: "",
                        type: "primary",
                        size: "small",
                        loading: r.value[t.id],
                        disabled: !pe(t),
                        title: R(t) ? "\u670D\u52A1\u5DF2\u5B89\u88C5" : "\u6CE8\u518C\u4E3A Windows \u670D\u52A1",
                        onClick: (v) => be(t)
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
                      i(n, {
                        link: "",
                        type: "success",
                        size: "small",
                        loading: r.value[t.id],
                        disabled: !Z(t),
                        title: Z(t) ? "\u542F\u52A8\u670D\u52A1" : "\u4EC5\u5DF2\u5B89\u88C5\u4E14\u5DF2\u505C\u6B62/\u6682\u505C\u7684\u670D\u52A1\u53EF\u542F\u52A8",
                        onClick: (v) => ke(t)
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
                      i(n, {
                        link: "",
                        type: "warning",
                        size: "small",
                        loading: r.value[t.id],
                        disabled: !w(t),
                        title: w(t) ? "\u505C\u6B62\u670D\u52A1" : "\u4EC5\u8FD0\u884C\u4E2D\u6216\u5DF2\u6682\u505C\u7684\u670D\u52A1\u53EF\u505C\u6B62",
                        onClick: (v) => Se(t)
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
                      i(n, {
                        link: "",
                        type: "primary",
                        size: "small",
                        loading: r.value[t.id],
                        disabled: !ee(t),
                        title: ee(t) ? "\u91CD\u542F\u670D\u52A1" : "\u4EC5\u8FD0\u884C\u4E2D\u6216\u5DF2\u6682\u505C\u7684\u670D\u52A1\u53EF\u91CD\u542F",
                        onClick: (v) => Ce(t)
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
                      i(n, {
                        link: "",
                        type: "danger",
                        size: "small",
                        loading: r.value[t.id],
                        disabled: !ae(t),
                        title: ae(t) ? "\u5378\u8F7D Windows \u670D\u52A1" : "\u4EC5\u5DF2\u5B89\u88C5\u7684\u670D\u52A1\u53EF\u5378\u8F7D",
                        onClick: (v) => _e(t)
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
                      R(t) ? (c(), b(n, {
                        key: 0,
                        link: "",
                        type: "primary",
                        size: "small",
                        loading: r.value[t.id],
                        disabled: !me(t),
                        title: "\u5C06\u5F53\u524D\u542F\u52A8\u53C2\u6570\u3001\u73AF\u5883\u53D8\u91CF\u4E0E\u91CD\u542F\u9000\u907F\u7B56\u7565\u540C\u6B65\u5199\u5165 NSSM",
                        onClick: (v) => Ne(t)
                      }, {
                        default: l(() => [
                          s(" \u540C\u6B65 NSSM \u914D\u7F6E ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "disabled",
                        "onClick"
                      ])) : N("", true),
                      i(n, {
                        link: "",
                        type: "info",
                        size: "small",
                        loading: r.value[t.id],
                        onClick: (v) => Te(t)
                      }, {
                        default: l(() => [
                          s(" \u5237\u65B0\u72B6\u6001 ")
                        ]),
                        _: 2
                      }, 1032, [
                        "loading",
                        "onClick"
                      ])
                    ], 64)) : N("", true),
                    ve(t) ? (c(), b(n, {
                      key: 1,
                      link: "",
                      type: "success",
                      size: "small",
                      loading: r.value[t.id],
                      title: "\u7ACB\u5373\u6267\u884C\u4E00\u6B21\u5E94\u7528\u7EA7\u5065\u5EB7\u68C0\u67E5\u63A2\u6D3B",
                      onClick: (v) => Me(t)
                    }, {
                      default: l(() => [
                        s(" \u63A2\u6D3B ")
                      ]),
                      _: 2
                    }, 1032, [
                      "loading",
                      "onClick"
                    ])) : N("", true),
                    i(n, {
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
                    i(n, {
                      link: "",
                      type: "success",
                      size: "small",
                      onClick: (v) => ye(t)
                    }, {
                      default: l(() => [
                        s(f(t.deployMode === "WebDirectory" ? "\u53D1\u5E03" : "\u5347\u7EA7"), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    i(n, {
                      link: "",
                      type: "warning",
                      size: "small",
                      onClick: (v) => he(t)
                    }, {
                      default: l(() => [
                        s(" \u5907\u4EFD\u56DE\u6EDA ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    t.deployMode !== "WebDirectory" ? (c(), b(n, {
                      key: 2,
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: (v) => ge(t)
                    }, {
                      default: l(() => [
                        s(" \u5B9E\u65F6\u65E5\u5FD7 ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ])) : N("", true),
                    i(n, {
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
                    i(n, {
                      link: "",
                      type: "danger",
                      size: "small",
                      loading: r.value[t.id],
                      disabled: !te(t),
                      title: te(t) ? "\u5220\u9664\u6258\u7BA1\u8BB0\u5F55" : "\u8BF7\u5148\u5378\u8F7D Windows \u670D\u52A1\u540E\u518D\u5220\u9664\u8BB0\u5F55",
                      onClick: (v) => xe(t)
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
          i(Fe, {
            visible: W.value,
            "onUpdate:visible": a[5] || (a[5] = (o) => W.value = o),
            onCreated: d
          }, null, 8, [
            "visible"
          ]),
          i(Le, {
            visible: A.value,
            "onUpdate:visible": a[6] || (a[6] = (o) => A.value = o),
            service: F.value,
            onRestarted: d
          }, null, 8, [
            "visible",
            "service"
          ]),
          i(Oe, {
            visible: P.value,
            "onUpdate:visible": a[7] || (a[7] = (o) => P.value = o),
            service: D.value,
            onCompleted: d,
            onPreserveUpdated: d,
            onOpenConfigDiff: fe
          }, null, 8, [
            "visible",
            "service"
          ]),
          i(He, {
            visible: L.value,
            "onUpdate:visible": a[8] || (a[8] = (o) => L.value = o),
            service: G.value,
            onCompleted: d
          }, null, 8, [
            "visible",
            "service"
          ]),
          i(qe, {
            visible: O.value,
            "onUpdate:visible": a[9] || (a[9] = (o) => O.value = o),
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
  Ba as default
};
