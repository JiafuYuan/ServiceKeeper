var __defProp = Object.defineProperty;
var __getOwnPropSymbols = Object.getOwnPropertySymbols;
var __hasOwnProp = Object.prototype.hasOwnProperty;
var __propIsEnum = Object.prototype.propertyIsEnumerable;
var __defNormalProp = (obj, key, value) => key in obj ? __defProp(obj, key, { enumerable: true, configurable: true, writable: true, value }) : obj[key] = value;
var __spreadValues = (a2, b) => {
  for (var prop in b || (b = {}))
    if (__hasOwnProp.call(b, prop))
      __defNormalProp(a2, prop, b[prop]);
  if (__getOwnPropSymbols)
    for (var prop of __getOwnPropSymbols(b)) {
      if (__propIsEnum.call(b, prop))
        __defNormalProp(a2, prop, b[prop]);
    }
  return a2;
};
var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as ve, q as v, y as G, A as _e, r as p, j as ye, o as u, c as m, b as a, i as e, Q as R, R as A, h as y, aQ as ge, e as h, g as r, f as c, U as s, w as be, V as I, a4 as ke, aA as J, __tla as __tla_0 } from "./index-CgKz9MIP.js";
import { R as he, P as xe, __tla as __tla_1 } from "./refresh--srGmd02.js";
import { u as N, __tla as __tla_2 } from "./hooks-DiD-x0J6.js";
import { a as we, __tla as __tla_3 } from "./service-BvDYF1k6.js";
import { g as Ce, a as Ve, __tla as __tla_4 } from "./upgrade-UQHEx3OM.js";
import { _ as Se, __tla as __tla_5 } from "./UpgradeDrawer.vue_vue_type_script_setup_true_lang-_sSQu9I_.js";
import { _ as Re, __tla as __tla_6 } from "./BackupRollbackDrawer.vue_vue_type_script_setup_true_lang-DSCLGG2z.js";
import "./sortable.esm-DI2ApVGn.js";
import { __tla as __tla_7 } from "./epTheme-VX-m8QtA.js";
import { __tla as __tla_8 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-Bqq0Y-VW.js";
import { __tla as __tla_9 } from "./config-Bp_cUc18.js";
let ra;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_3;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_4;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_5;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_6;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_7;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_8;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_9;
    } catch (e2) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let Ne, Fe, ze, Be, Te, Pe, $e, Ue, De, Ae, Ie, Me, Le, Ke, Qe, He, Oe, qe, We, je, Ee, Ge;
  Ne = {
    class: "main"
  };
  Fe = {
    class: "font-mono font-medium"
  };
  ze = {
    key: 1,
    class: "text-gray-400"
  };
  Be = [
    "title"
  ];
  Te = {
    class: "text-[11px] text-gray-400"
  };
  Pe = {
    key: 1,
    class: "text-gray-400"
  };
  $e = {
    key: 1,
    class: "text-gray-400"
  };
  Ue = {
    class: "text-xs"
  };
  De = {
    class: "flex items-center gap-2"
  };
  Ae = {
    class: "flex flex-col gap-4 min-h-[240px]"
  };
  Ie = {
    class: "font-mono font-medium"
  };
  Me = {
    class: "font-mono text-xs break-all"
  };
  Le = {
    class: "font-mono text-xs break-all"
  };
  Ke = c("div", {
    class: "text-sm font-medium mb-2"
  }, "\u6267\u884C\u6B65\u9AA4\u65F6\u95F4\u8F74", -1);
  Qe = {
    class: "text-xs font-medium"
  };
  He = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  Oe = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  qe = {
    class: "text-sm font-medium mb-2"
  };
  We = {
    class: "font-mono text-xs"
  };
  je = {
    key: 0,
    class: "font-mono text-xs text-blue-600"
  };
  Ee = {
    key: 1,
    class: "text-gray-400"
  };
  Ge = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  ra = ve({
    name: "KeeperUpgrades",
    __name: "index",
    setup(Je) {
      const M = v(), V = v(false), x = v([]), L = v([]), F = v(false), z = v(false), n = v(null), B = v(false), K = v(null), T = v(false), Q = v(null), d = G({
        serviceId: "",
        operationType: "",
        status: "",
        keyword: "",
        skipCount: 1,
        maxResultCount: 15
      }), w = G({
        total: 0,
        pageSize: 15,
        currentPage: 1,
        background: true
      }), S = {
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
          label: "\u6210\u529F",
          type: "success"
        },
        Failed: {
          label: "\u5931\u8D25",
          type: "danger"
        },
        RolledBack: {
          label: "\u5DF2\u81EA\u52A8\u56DE\u6EDA",
          type: "warning"
        }
      }, X = [
        {
          label: "\u6210\u529F",
          value: "Succeeded"
        },
        {
          label: "\u5DF2\u81EA\u52A8\u56DE\u6EDA",
          value: "RolledBack"
        },
        {
          label: "\u5931\u8D25",
          value: "Failed"
        },
        {
          label: "\u51C6\u5907\u4E2D",
          value: "Pending"
        },
        {
          label: "\u505C\u670D\u4E2D",
          value: "Stopping"
        },
        {
          label: "\u5907\u4EFD\u4E2D",
          value: "BackingUp"
        },
        {
          label: "\u90E8\u7F72\u4E2D",
          value: "Deploying"
        },
        {
          label: "\u542F\u52A8\u4E2D",
          value: "Starting"
        },
        {
          label: "\u5065\u5EB7\u68C0\u67E5\u4E2D",
          value: "HealthChecking"
        }
      ], Y = [
        {
          label: "\u6267\u884C\u65F6\u95F4",
          prop: "startedAt",
          width: 168
        },
        {
          label: "\u670D\u52A1\u540D",
          prop: "serviceName",
          minWidth: 140,
          slot: "serviceName"
        },
        {
          label: "\u64CD\u4F5C\u7C7B\u578B",
          prop: "operationType",
          width: 96,
          slot: "operationType"
        },
        {
          label: "\u76EE\u6807\u7248\u672C",
          prop: "targetVersion",
          width: 110,
          slot: "targetVersion"
        },
        {
          label: "\u5347\u7EA7\u5305 / \u5927\u5C0F",
          prop: "packageFileName",
          minWidth: 200,
          slot: "packageInfo"
        },
        {
          label: "\u72B6\u6001",
          prop: "status",
          width: 110,
          slot: "status"
        },
        {
          label: "\u8DF3\u8FC7\u4FDD\u7559\u6570",
          prop: "skippedFileCount",
          width: 100,
          slot: "skippedCount"
        },
        {
          label: "\u81EA\u52A8\u56DE\u6EDA",
          prop: "autoRolledBack",
          width: 95,
          slot: "autoRolledBack"
        },
        {
          label: "\u8017\u65F6",
          prop: "durationMs",
          width: 95,
          slot: "durationMs"
        },
        {
          label: "\u64CD\u4F5C\u4EBA",
          prop: "operatorName",
          width: 100
        },
        {
          label: "\u64CD\u4F5C",
          fixed: "right",
          width: 170,
          slot: "operation"
        }
      ];
      function H(l) {
        return !l || l <= 0 ? "-" : l < 1024 ? `${l} B` : l < 1024 * 1024 ? `${(l / 1024).toFixed(1)} KB` : `${(l / (1024 * 1024)).toFixed(2)} MB`;
      }
      function P(l) {
        return l == null || l < 0 ? "0 ms" : l < 1e3 ? `${l} ms` : `${(l / 1e3).toFixed(2)} s`;
      }
      function O(l) {
        return l === "PreservedAndSavedAsNew" ? {
          label: "\u5DF2\u4FDD\u7559\u5E76\u53E6\u5B58 .new",
          type: "warning"
        } : l === "PreservedSkipped" ? {
          label: "\u5DF2\u8DF3\u8FC7\u4FDD\u62A4\u73B0\u7F51",
          type: "info"
        } : l === "CreatedMissingPreserved" ? {
          label: "\u73B0\u7F51\u7F3A\u5931\u5DF2\u8865\u5EFA",
          type: "success"
        } : {
          label: l,
          type: "primary"
        };
      }
      function q() {
        return __async(this, null, function* () {
          try {
            const l = yield we({
              skipCount: 1,
              maxResultCount: 200
            });
            x.value = l.data.items || [];
          } catch (e2) {
          }
        });
      }
      function g() {
        return __async(this, null, function* () {
          V.value = true;
          try {
            const l = __spreadValues({}, ke(d));
            l.serviceId || delete l.serviceId, l.operationType || delete l.operationType, l.status || delete l.status, l.keyword || delete l.keyword;
            const o = yield Ce(l);
            L.value = o.data.items || [], w.total = o.data.totalCount || 0;
          } catch (e2) {
          } finally {
            V.value = false;
          }
        });
      }
      function Z() {
        var _a;
        (_a = M.value) == null ? void 0 : _a.resetFields(), d.serviceId = "", d.operationType = "", d.status = "", d.keyword = "", d.skipCount = 1, w.currentPage = 1, g();
      }
      function ee(l) {
        d.maxResultCount = l, w.pageSize = l, g();
      }
      function ae(l) {
        d.skipCount = l, w.currentPage = l, g();
      }
      function le(l) {
        return __async(this, null, function* () {
          F.value = true, z.value = true, n.value = null;
          try {
            const o = yield Ve(l.id);
            n.value = o.data;
          } catch (e2) {
          } finally {
            z.value = false;
          }
        });
      }
      function W(l) {
        var _a;
        const o = l || d.serviceId;
        return o ? (_a = x.value.find((b) => b.id === o)) != null ? _a : null : x.value.length === 1 ? x.value[0] : null;
      }
      function te(l) {
        const o = W(l);
        if (!o) {
          J("\u8BF7\u5148\u5728\u7B5B\u9009\u680F\u4E2D\u9009\u62E9\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1", {
            type: "warning"
          });
          return;
        }
        K.value = {
          id: o.id,
          serviceName: o.serviceName,
          displayName: o.displayName,
          currentVersion: o.currentVersion,
          preservePatterns: o.preservePatterns,
          autoRollbackOnFail: o.autoRollbackOnFail,
          stopTimeoutSeconds: o.stopTimeoutSeconds,
          healthCheckSeconds: o.healthCheckSeconds
        }, B.value = true;
      }
      function j(l) {
        const o = W(l);
        if (!o) {
          J("\u8BF7\u5148\u5728\u7B5B\u9009\u680F\u4E2D\u9009\u62E9\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1", {
            type: "warning"
          });
          return;
        }
        Q.value = {
          id: o.id,
          serviceName: o.serviceName,
          displayName: o.displayName,
          currentVersion: o.currentVersion
        }, T.value = true;
      }
      function E() {
        q(), g();
      }
      return _e(() => {
        q(), g();
      }), (l, o) => {
        const b = p("el-option"), $ = p("el-select"), C = p("el-form-item"), oe = p("el-input"), k = p("el-button"), ne = p("el-form"), _ = p("el-tag"), se = p("pure-table"), f = p("el-descriptions-item"), ie = p("el-descriptions"), re = p("el-alert"), ue = p("el-timeline-item"), de = p("el-timeline"), U = p("el-table-column"), pe = p("el-table"), ce = p("el-drawer"), me = ye("loading");
        return u(), m("div", Ne, [
          a(ne, {
            ref_key: "searchFormRef",
            ref: M,
            inline: true,
            model: d,
            class: "search-form bg-bg_color w-[99/100] pl-6 pt-[12px] overflow-auto"
          }, {
            default: e(() => [
              a(C, {
                label: "\u6258\u7BA1\u670D\u52A1",
                prop: "serviceId"
              }, {
                default: e(() => [
                  a($, {
                    modelValue: d.serviceId,
                    "onUpdate:modelValue": o[0] || (o[0] = (t) => d.serviceId = t),
                    placeholder: "\u5168\u90E8\u670D\u52A1",
                    clearable: "",
                    filterable: "",
                    class: "!w-[200px]"
                  }, {
                    default: e(() => [
                      (u(true), m(R, null, A(x.value, (t) => (u(), y(b, {
                        key: t.id,
                        label: `${t.serviceName} (${t.displayName})`,
                        value: t.id
                      }, null, 8, [
                        "label",
                        "value"
                      ]))), 128))
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              a(C, {
                label: "\u64CD\u4F5C\u7C7B\u578B",
                prop: "operationType"
              }, {
                default: e(() => [
                  a($, {
                    modelValue: d.operationType,
                    "onUpdate:modelValue": o[1] || (o[1] = (t) => d.operationType = t),
                    placeholder: "\u5168\u90E8\u7C7B\u578B",
                    clearable: "",
                    class: "!w-[120px]"
                  }, {
                    default: e(() => [
                      a(b, {
                        label: "\u5B89\u5168\u5347\u7EA7",
                        value: "Upgrade"
                      }),
                      a(b, {
                        label: "\u5907\u4EFD\u56DE\u6EDA",
                        value: "Rollback"
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              a(C, {
                label: "\u72B6\u6001",
                prop: "status"
              }, {
                default: e(() => [
                  a($, {
                    modelValue: d.status,
                    "onUpdate:modelValue": o[2] || (o[2] = (t) => d.status = t),
                    placeholder: "\u5168\u90E8\u72B6\u6001",
                    clearable: "",
                    class: "!w-[130px]"
                  }, {
                    default: e(() => [
                      (u(), m(R, null, A(X, (t) => a(b, {
                        key: t.value,
                        label: t.label,
                        value: t.value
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
              a(C, {
                label: "\u5173\u952E\u8BCD",
                prop: "keyword"
              }, {
                default: e(() => [
                  a(oe, {
                    modelValue: d.keyword,
                    "onUpdate:modelValue": o[3] || (o[3] = (t) => d.keyword = t),
                    placeholder: "\u670D\u52A1\u540D / \u5305\u540D / \u7248\u672C / \u64CD\u4F5C\u4EBA",
                    clearable: "",
                    class: "!w-[220px]",
                    onKeyup: ge(g, [
                      "enter"
                    ])
                  }, null, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              a(C, null, {
                default: e(() => [
                  a(k, {
                    type: "primary",
                    icon: h(N)("ri:search-line"),
                    loading: V.value,
                    onClick: g
                  }, {
                    default: e(() => [
                      r(" \u641C\u7D22 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ]),
                  a(k, {
                    icon: h(N)(h(he)),
                    onClick: Z
                  }, {
                    default: e(() => [
                      r(" \u91CD\u7F6E ")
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
          a(h(xe), {
            title: "\u5347\u7EA7\u4E0E\u56DE\u6EDA\u4E2D\u5FC3",
            columns: Y,
            onRefresh: g
          }, {
            buttons: e(() => [
              a(k, {
                type: "primary",
                icon: h(N)("ri:upload-cloud-2-line"),
                onClick: o[4] || (o[4] = (t) => te())
              }, {
                default: e(() => [
                  r(" \u53D1\u8D77\u5B89\u5168\u5347\u7EA7 ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ]),
              a(k, {
                type: "warning",
                icon: h(N)("ri:history-line"),
                onClick: o[5] || (o[5] = (t) => j())
              }, {
                default: e(() => [
                  r(" \u5386\u53F2\u5907\u4EFD\u56DE\u6EDA ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ])
            ]),
            default: e(({ size: t, dynamicColumns: D }) => [
              a(se, {
                "row-key": "id",
                adaptive: "",
                adaptiveConfig: {
                  offsetBottom: 108
                },
                "align-whole": "left",
                "table-layout": "auto",
                loading: V.value,
                size: t,
                data: L.value,
                columns: D,
                pagination: w,
                paginationSmall: t === "small",
                "header-cell-style": {
                  background: "var(--el-fill-color-light)",
                  color: "var(--el-text-color-primary)"
                },
                onPageSizeChange: ee,
                onPageCurrentChange: ae
              }, {
                serviceName: e(({ row: i }) => [
                  c("span", Fe, s(i.serviceName), 1)
                ]),
                operationType: e(({ row: i }) => [
                  a(_, {
                    type: i.operationType === "Rollback" ? "warning" : "primary",
                    size: "small",
                    effect: "light"
                  }, {
                    default: e(() => [
                      r(s(i.operationType === "Rollback" ? "\u5907\u4EFD\u56DE\u6EDA" : "\u5B89\u5168\u5347\u7EA7"), 1)
                    ]),
                    _: 2
                  }, 1032, [
                    "type"
                  ])
                ]),
                targetVersion: e(({ row: i }) => [
                  i.targetVersion ? (u(), y(_, {
                    key: 0,
                    size: "small",
                    effect: "plain"
                  }, {
                    default: e(() => [
                      r(s(i.targetVersion), 1)
                    ]),
                    _: 2
                  }, 1024)) : (u(), m("span", ze, "-"))
                ]),
                packageInfo: e(({ row: i }) => [
                  c("div", {
                    class: "truncate",
                    title: i.packageFileName || "-"
                  }, s(i.packageFileName || "-"), 9, Be),
                  c("div", Te, s(H(i.packageSizeBytes)), 1)
                ]),
                status: e(({ row: i }) => {
                  var _a, _b;
                  return [
                    a(_, {
                      type: (_b = (_a = S[i.status]) == null ? void 0 : _a.type) != null ? _b : "info",
                      size: "small"
                    }, {
                      default: e(() => {
                        var _a2, _b2;
                        return [
                          r(s((_b2 = (_a2 = S[i.status]) == null ? void 0 : _a2.label) != null ? _b2 : i.status), 1)
                        ];
                      }),
                      _: 2
                    }, 1032, [
                      "type"
                    ])
                  ];
                }),
                skippedCount: e(({ row: i }) => [
                  i.skippedFileCount > 0 ? (u(), y(_, {
                    key: 0,
                    size: "small",
                    type: "warning",
                    effect: "plain"
                  }, {
                    default: e(() => [
                      r(s(i.skippedFileCount) + " \u9879 ", 1)
                    ]),
                    _: 2
                  }, 1024)) : (u(), m("span", Pe, "0"))
                ]),
                autoRolledBack: e(({ row: i }) => [
                  i.autoRolledBack ? (u(), y(_, {
                    key: 0,
                    size: "small",
                    type: "warning"
                  }, {
                    default: e(() => [
                      r(" \u662F ")
                    ]),
                    _: 1
                  })) : (u(), m("span", $e, "\u5426"))
                ]),
                durationMs: e(({ row: i }) => [
                  c("span", Ue, s(P(i.durationMs)), 1)
                ]),
                operation: e(({ row: i }) => [
                  c("div", De, [
                    a(k, {
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: (fe) => le(i)
                    }, {
                      default: e(() => [
                        r(" \u67E5\u770B\u660E\u7EC6 ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ]),
                    a(k, {
                      link: "",
                      type: "warning",
                      size: "small",
                      onClick: (fe) => j(i.serviceId)
                    }, {
                      default: e(() => [
                        r(" \u56DE\u6EDA\u5907\u4EFD ")
                      ]),
                      _: 2
                    }, 1032, [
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
          a(ce, {
            modelValue: F.value,
            "onUpdate:modelValue": o[6] || (o[6] = (t) => F.value = t),
            title: "\u5347\u7EA7 / \u56DE\u6EDA\u6267\u884C\u660E\u7EC6",
            size: "760px",
            "destroy-on-close": ""
          }, {
            default: e(() => [
              be((u(), m("div", Ae, [
                n.value ? (u(), m(R, {
                  key: 0
                }, [
                  a(ie, {
                    column: 2,
                    border: "",
                    size: "small"
                  }, {
                    default: e(() => [
                      a(f, {
                        label: "\u670D\u52A1\u540D"
                      }, {
                        default: e(() => [
                          c("span", Ie, s(n.value.serviceName), 1)
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "\u64CD\u4F5C\u7C7B\u578B"
                      }, {
                        default: e(() => [
                          a(_, {
                            type: n.value.operationType === "Rollback" ? "warning" : "primary",
                            size: "small"
                          }, {
                            default: e(() => [
                              r(s(n.value.operationType === "Rollback" ? "\u5907\u4EFD\u56DE\u6EDA" : "\u5B89\u5168\u5347\u7EA7"), 1)
                            ]),
                            _: 1
                          }, 8, [
                            "type"
                          ])
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "\u6267\u884C\u72B6\u6001"
                      }, {
                        default: e(() => {
                          var _a, _b;
                          return [
                            a(_, {
                              type: (_b = (_a = S[n.value.status]) == null ? void 0 : _a.type) != null ? _b : "info",
                              size: "small"
                            }, {
                              default: e(() => {
                                var _a2, _b2;
                                return [
                                  r(s((_b2 = (_a2 = S[n.value.status]) == null ? void 0 : _a2.label) != null ? _b2 : n.value.status), 1)
                                ];
                              }),
                              _: 1
                            }, 8, [
                              "type"
                            ]),
                            n.value.autoRolledBack ? (u(), y(_, {
                              key: 0,
                              size: "small",
                              type: "warning",
                              class: "ml-1.5"
                            }, {
                              default: e(() => [
                                r(" \u81EA\u52A8\u56DE\u6EDA\u5DF2\u6062\u590D ")
                              ]),
                              _: 1
                            })) : I("", true)
                          ];
                        }),
                        _: 1
                      }),
                      a(f, {
                        label: "\u76EE\u6807\u7248\u672C"
                      }, {
                        default: e(() => [
                          r(s(n.value.targetVersion || "-"), 1)
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "\u5347\u7EA7\u5305\u540D\u79F0"
                      }, {
                        default: e(() => [
                          r(s(n.value.packageFileName || "-"), 1)
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "\u5347\u7EA7\u5305\u5927\u5C0F"
                      }, {
                        default: e(() => [
                          r(s(H(n.value.packageSizeBytes)), 1)
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "\u5F00\u59CB\u65F6\u95F4"
                      }, {
                        default: e(() => [
                          r(s(n.value.startedAt), 1)
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "\u7ED3\u675F\u65F6\u95F4 / \u8017\u65F6"
                      }, {
                        default: e(() => [
                          r(s(n.value.finishedAt || "-") + "\uFF08" + s(P(n.value.durationMs)) + "\uFF09 ", 1)
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "\u64CD\u4F5C\u4EBA"
                      }, {
                        default: e(() => [
                          r(s(n.value.operatorName || "-"), 1)
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "\u8DF3\u8FC7\u4FDD\u7559\u6587\u4EF6\u6570"
                      }, {
                        default: e(() => [
                          r(s(n.value.skippedFiles.length) + " \u9879 ", 1)
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "SHA256",
                        span: 2
                      }, {
                        default: e(() => [
                          c("code", Me, s(n.value.packageSha256 || "-"), 1)
                        ]),
                        _: 1
                      }),
                      a(f, {
                        label: "\u5907\u4EFD\u76EE\u5F55\u8DEF\u5F84",
                        span: 2
                      }, {
                        default: e(() => [
                          c("code", Le, s(n.value.backupPath || "-"), 1)
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  n.value.errorMessage ? (u(), y(re, {
                    key: 0,
                    type: n.value.autoRolledBack ? "warning" : "error",
                    "show-icon": "",
                    closable: false,
                    title: "\u9519\u8BEF / \u56DE\u6EDA\u539F\u56E0",
                    description: n.value.errorMessage
                  }, null, 8, [
                    "type",
                    "description"
                  ])) : I("", true),
                  c("div", null, [
                    Ke,
                    n.value.steps.length > 0 ? (u(), y(de, {
                      key: 0
                    }, {
                      default: e(() => [
                        (u(true), m(R, null, A(n.value.steps, (t, D) => (u(), y(ue, {
                          key: D,
                          type: t.isSuccess ? "success" : "danger",
                          timestamp: `${t.startedAt} ~ ${t.finishedAt} \xB7 ${P(t.durationMs)}`
                        }, {
                          default: e(() => [
                            c("div", Qe, [
                              c("span", null, s(t.stepName), 1),
                              a(_, {
                                size: "small",
                                effect: "plain",
                                class: "ml-1.5"
                              }, {
                                default: e(() => [
                                  r(s(t.stage), 1)
                                ]),
                                _: 2
                              }, 1024)
                            ]),
                            c("div", He, s(t.message), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type",
                          "timestamp"
                        ]))), 128))
                      ]),
                      _: 1
                    })) : (u(), m("div", Oe, "\u6682\u65E0\u6B65\u9AA4\u8BB0\u5F55"))
                  ]),
                  c("div", null, [
                    c("div", qe, " \u4FDD\u7559\u767D\u540D\u5355\u8DF3\u8FC7\u4E0E .new \u5BF9\u6BD4\u6E05\u5355\uFF08\u5171 " + s(n.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    n.value.skippedFiles.length > 0 ? (u(), y(pe, {
                      key: 0,
                      data: n.value.skippedFiles,
                      border: "",
                      size: "small"
                    }, {
                      default: e(() => [
                        a(U, {
                          label: "\u73B0\u7F51\u4FDD\u7559\u6587\u4EF6",
                          prop: "relativePath",
                          "min-width": "200"
                        }, {
                          default: e(({ row: t }) => [
                            c("code", We, s(t.relativePath), 1)
                          ]),
                          _: 1
                        }),
                        a(U, {
                          label: "\u5904\u7406\u52A8\u4F5C",
                          width: "165"
                        }, {
                          default: e(({ row: t }) => [
                            a(_, {
                              type: O(t.action).type,
                              size: "small"
                            }, {
                              default: e(() => [
                                r(s(O(t.action).label), 1)
                              ]),
                              _: 2
                            }, 1032, [
                              "type"
                            ])
                          ]),
                          _: 1
                        }),
                        a(U, {
                          label: ".new \u53C2\u8003\u6587\u4EF6\u8DEF\u5F84",
                          prop: "newFileRelativePath",
                          "min-width": "200"
                        }, {
                          default: e(({ row: t }) => [
                            t.newFileRelativePath ? (u(), m("code", je, s(t.newFileRelativePath), 1)) : (u(), m("span", Ee, "-"))
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])) : (u(), m("div", Ge, " \u672C\u6B21\u6267\u884C\u672A\u89E6\u53D1\u4FDD\u7559\u6587\u4EF6\u8DF3\u8FC7\u6216 .new \u53E6\u5B58\u3002 "))
                  ])
                ], 64)) : I("", true)
              ])), [
                [
                  me,
                  z.value
                ]
              ])
            ]),
            _: 1
          }, 8, [
            "modelValue"
          ]),
          a(Se, {
            visible: B.value,
            "onUpdate:visible": o[7] || (o[7] = (t) => B.value = t),
            service: K.value,
            onCompleted: E
          }, null, 8, [
            "visible",
            "service"
          ]),
          a(Re, {
            visible: T.value,
            "onUpdate:visible": o[8] || (o[8] = (t) => T.value = t),
            service: Q.value,
            onCompleted: E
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
  ra as default
};
