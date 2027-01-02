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
import { d as ne, v as w, q as g, J as re, L as oe, aO as ce, r as u, j as ue, o as i, h as d, i as l, c as b, f as o, g as p, U as c, b as r, e as de, V as v, w as pe, Q as j, R as O, aP as ve, aA as W, __tla as __tla_0 } from "./index-CDYRLFwy.js";
import { u as me, __tla as __tla_1 } from "./hooks-NAIvZLkS.js";
import { c as fe, r as ge, b as _e, __tla as __tla_2 } from "./upgrade-2cQjhmB7.js";
let Le;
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
  })()
]).then(() => __async(void 0, null, function* () {
  let ye, he, ke, be, xe, Se, we, Be, Ce, Ie, $e, Ve, Me, ze, Pe, Fe, Ne, De, Te, Ae;
  ye = {
    key: 0,
    class: "flex flex-col gap-4"
  };
  he = {
    class: "flex flex-wrap items-center justify-between gap-2 p-3 rounded border border-gray-200 dark:border-gray-700 bg-gray-50 dark:bg-gray-800/50"
  };
  ke = {
    class: "flex flex-col gap-1"
  };
  be = {
    class: "text-xs text-gray-500"
  };
  xe = {
    class: "font-mono"
  };
  Se = o("span", {
    class: "text-xs"
  }, " \u540C\u65F6\u8FD8\u539F\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\uFF08\u9ED8\u8BA4\u4E0D\u8FD8\u539F\u4EE5\u4FDD\u62A4\u73B0\u7F51 appsettings / logs / data\uFF09 ", -1);
  we = {
    class: "font-mono font-medium"
  };
  Be = [
    "title"
  ];
  Ce = {
    key: 1,
    class: "text-gray-400"
  };
  Ie = {
    class: "text-[11px] text-gray-400"
  };
  $e = {
    key: 2,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  Ve = {
    class: "flex flex-wrap items-center justify-between gap-2"
  };
  Me = {
    class: "text-sm font-medium"
  };
  ze = {
    key: 0,
    class: "text-xs font-normal text-blue-500 ml-2"
  };
  Pe = {
    class: "flex flex-wrap items-center gap-2"
  };
  Fe = {
    class: "text-xs text-gray-500"
  };
  Ne = {
    class: "text-xs font-medium"
  };
  De = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  Te = {
    key: 2
  };
  Ae = {
    class: "text-xs font-medium text-gray-500 mb-1.5"
  };
  Le = ne({
    __name: "BackupRollbackDrawer",
    props: {
      visible: {
        type: Boolean
      },
      service: {}
    },
    emits: [
      "update:visible",
      "completed"
    ],
    setup(q, { emit: J }) {
      const m = q, T = J, A = w({
        get: () => m.visible,
        set: (e) => T("update:visible", e)
      }), V = w(() => {
        var _a;
        return ((_a = m.service) == null ? void 0 : _a.deployMode) === "WebDirectory";
      }), C = g(false), B = g(""), M = g([]), x = g(false), _ = g(""), y = g(""), a = g(null), z = g(false);
      let I = null, $ = false;
      const P = w(() => !!_.value || a.value !== null && !a.value.isTerminal), K = w(() => [
        {
          key: "Pending",
          title: "\u6821\u9A8C\u5907\u4EFD"
        },
        {
          key: "Stopping",
          title: V.value ? "\u505C\u670D(\u8DF3\u8FC7)" : "\u505C\u6B62\u670D\u52A1"
        },
        {
          key: "BackingUp",
          title: "\u51C6\u5907\u8FD8\u539F"
        },
        {
          key: "Deploying",
          title: "\u8FD8\u539F\u6587\u4EF6"
        },
        {
          key: "Starting",
          title: V.value ? "\u542F\u52A8(\u8DF3\u8FC7)" : "\u542F\u52A8\u670D\u52A1"
        },
        {
          key: "HealthChecking",
          title: V.value ? "\u5065\u5EB7\u68C0\u67E5(\u8DF3\u8FC7)" : "\u5065\u5EB7\u89C2\u5BDF"
        }
      ]), Q = w(() => a.value ? a.value.status === "Succeeded" ? 6 : Math.max(0, Math.min(5, a.value.currentStageIndex)) : 0), G = w(() => {
        var _a;
        const e = (_a = a.value) == null ? void 0 : _a.status;
        return e ? e === "Succeeded" ? "finish" : e === "Failed" || e === "RolledBack" ? "error" : "process" : "process";
      }), R = {
        Pending: {
          label: "\u51C6\u5907\u4E2D",
          type: "info"
        },
        Stopping: {
          label: "\u505C\u670D\u4E2D",
          type: "warning"
        },
        BackingUp: {
          label: "\u51C6\u5907\u4E2D",
          type: "primary"
        },
        Deploying: {
          label: "\u8FD8\u539F\u4E2D",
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
          label: "\u56DE\u6EDA\u6210\u529F",
          type: "success"
        },
        Failed: {
          label: "\u56DE\u6EDA\u5931\u8D25",
          type: "danger"
        },
        RolledBack: {
          label: "\u5DF2\u56DE\u6EDA",
          type: "warning"
        }
      };
      function X(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function F(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function N(e, s) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || s;
      }
      function S() {
        I !== null && (clearInterval(I), I = null), z.value = false, $ = false;
      }
      function U(e, s) {
        return __async(this, null, function* () {
          if (!($ || !e)) {
            $ = true;
            try {
              const n = (yield _e(e)).data;
              a.value = n, n.isTerminal && (S(), _.value = "", n.status === "Succeeded" ? W(`\u670D\u52A1\u300C${n.serviceName}\u300D\u5DF2\u6210\u529F\u56DE\u6EDA\u81F3 ${s}`, {
                type: "success"
              }) : W(n.errorMessage || "\u56DE\u6EDA\u6267\u884C\u5931\u8D25\uFF0C\u8BF7\u67E5\u770B\u6B65\u9AA4\u660E\u7EC6", {
                type: "error"
              }), T("completed", n));
            } catch (h) {
              y.value = N(h, "\u8F6E\u8BE2\u56DE\u6EDA\u8FDB\u5EA6\u5931\u8D25");
            } finally {
              $ = false;
            }
          }
        });
      }
      function Y(e, s) {
        S(), z.value = true, U(e, s), I = setInterval(() => {
          U(e, s);
        }, 1e3);
      }
      function E() {
        return __async(this, null, function* () {
          if (m.service) {
            C.value = true, B.value = "";
            try {
              const e = yield fe(m.service.id);
              M.value = e.data || [];
            } catch (e) {
              M.value = [], B.value = N(e, "\u83B7\u53D6\u5386\u53F2\u65E5\u671F\u5907\u4EFD\u5217\u8868\u5931\u8D25");
            } finally {
              C.value = false;
            }
          }
        });
      }
      function Z(e) {
        return __async(this, null, function* () {
          if (!m.service || !e.hasValidArchive || P.value) return;
          const s = x.value ? "\u6CE8\u610F\uFF1A\u60A8\u5DF2\u52FE\u9009\u300C\u540C\u65F6\u8FD8\u539F\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\u300D\uFF0C\u5907\u4EFD\u4E2D\u7684\u914D\u7F6E\u5C06\u8986\u76D6\u5F53\u524D\u73B0\u7F51\u914D\u7F6E\uFF01" : "\u9ED8\u8BA4\u4E0D\u8986\u76D6\u73B0\u7F51\u4FDD\u7559\u767D\u540D\u5355\u914D\u7F6E\u6587\u4EF6\uFF08\u5982 appsettings.json / logs / data\uFF09\u3002";
          try {
            yield ve.confirm(`\u786E\u5B9A\u5C06\u670D\u52A1\u300C${m.service.serviceName}\u300D\u4E00\u952E\u56DE\u6EDA\u5230\u5386\u53F2\u5907\u4EFD\u300C${e.backupId}\u300D\uFF08\u539F\u7248\u672C\uFF1A${e.version || "\u672A\u8BB0\u5F55"}\uFF09\u5417\uFF1F${s}`, "\u786E\u8BA4\u4E00\u952E\u56DE\u6EDA", {
              confirmButtonText: "\u786E\u8BA4\u4E00\u952E\u56DE\u6EDA",
              cancelButtonText: "\u53D6\u6D88",
              type: x.value ? "error" : "warning"
            });
          } catch (e2) {
            return;
          }
          _.value = e.backupId, y.value = "", a.value = null;
          try {
            const n = (yield ge(m.service.id, {
              backupId: e.backupId,
              restorePreservedFiles: x.value
            })).data;
            a.value = {
              upgradeLogId: n.upgradeLogId,
              serviceId: n.serviceId,
              serviceName: n.serviceName,
              operationType: n.operationType,
              status: n.status,
              isTerminal: false,
              currentStageIndex: 0,
              totalStages: 6,
              healthCheckSeconds: 0,
              healthCheckRemainingSeconds: null,
              autoRolledBack: false,
              durationMs: 0,
              startedAt: n.startedAt,
              steps: [],
              skippedFiles: []
            }, Y(n.upgradeLogId, e.backupId);
          } catch (h) {
            y.value = N(h, "\u63D0\u4EA4\u5F02\u6B65\u56DE\u6EDA\u4EFB\u52A1\u5931\u8D25"), _.value = "";
          }
        });
      }
      return re(() => {
        var _a;
        return [
          m.visible,
          (_a = m.service) == null ? void 0 : _a.id
        ];
      }, ([e, s]) => {
        if (!e) {
          S();
          return;
        }
        e && s && (S(), x.value = false, _.value = "", y.value = "", a.value = null, E());
      }), oe(() => {
        S();
      }), ce(() => {
        S();
      }), (e, s) => {
        var _a, _b;
        const h = u("el-checkbox"), n = u("el-button"), D = u("el-alert"), f = u("el-table-column"), k = u("el-tag"), L = u("el-table"), ee = u("el-step"), te = u("el-steps"), ae = u("el-timeline-item"), le = u("el-timeline"), se = u("el-drawer"), ie = ue("loading");
        return i(), d(se, {
          modelValue: A.value,
          "onUpdate:modelValue": s[3] || (s[3] = (t) => A.value = t),
          title: `\u5386\u53F2\u5907\u4EFD\u56DE\u6EDA \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "780px",
          "destroy-on-close": ""
        }, {
          default: l(() => {
            var _a2, _b2;
            return [
              e.service ? (i(), b("div", ye, [
                o("div", he, [
                  o("div", ke, [
                    o("div", be, [
                      p(" \u5907\u4EFD\u5B58\u50A8\u76EE\u5F55\uFF1A"),
                      o("code", xe, "backups/" + c(e.service.serviceName) + "/<yyyy-MM-dd_HHmmss>/", 1)
                    ]),
                    r(h, {
                      modelValue: x.value,
                      "onUpdate:modelValue": s[0] || (s[0] = (t) => x.value = t),
                      disabled: P.value
                    }, {
                      default: l(() => [
                        Se
                      ]),
                      _: 1
                    }, 8, [
                      "modelValue",
                      "disabled"
                    ])
                  ]),
                  r(n, {
                    size: "small",
                    icon: de(me)("ep:refresh"),
                    loading: C.value,
                    onClick: E
                  }, {
                    default: l(() => [
                      p(" \u5237\u65B0\u5907\u4EFD\u5217\u8868 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ])
                ]),
                B.value ? (i(), d(D, {
                  key: 0,
                  type: "error",
                  "show-icon": "",
                  title: B.value,
                  onClose: s[1] || (s[1] = (t) => B.value = "")
                }, null, 8, [
                  "title"
                ])) : v("", true),
                y.value ? (i(), d(D, {
                  key: 1,
                  type: "error",
                  "show-icon": "",
                  title: y.value,
                  onClose: s[2] || (s[2] = (t) => y.value = "")
                }, null, 8, [
                  "title"
                ])) : v("", true),
                pe((i(), d(L, {
                  data: M.value,
                  border: "",
                  size: "small",
                  "empty-text": "\u6682\u65E0\u5386\u53F2\u65E5\u671F\u5907\u4EFD\uFF0C\u9996\u6B21\u6267\u884C\u5347\u7EA7\u65F6\u5C06\u81EA\u52A8\u751F\u6210"
                }, {
                  default: l(() => [
                    r(f, {
                      label: "\u5907\u4EFD\u6807\u8BC6 (\u65E5\u671F\u65F6\u95F4)",
                      prop: "backupId",
                      "min-width": "180"
                    }, {
                      default: l(({ row: t }) => [
                        o("div", we, c(t.backupId), 1),
                        o("div", {
                          class: "text-[11px] text-gray-400 truncate",
                          title: t.relativePath
                        }, c(t.relativePath), 9, Be)
                      ]),
                      _: 1
                    }),
                    r(f, {
                      label: "\u5907\u4EFD\u65F6\u95F4",
                      prop: "createdAt",
                      width: "165"
                    }),
                    r(f, {
                      label: "\u539F\u7248\u672C",
                      prop: "version",
                      width: "100"
                    }, {
                      default: l(({ row: t }) => [
                        t.version ? (i(), d(k, {
                          key: 0,
                          size: "small",
                          effect: "plain"
                        }, {
                          default: l(() => [
                            p(c(t.version), 1)
                          ]),
                          _: 2
                        }, 1024)) : (i(), b("span", Ce, "-"))
                      ]),
                      _: 1
                    }),
                    r(f, {
                      label: "\u5927\u5C0F / \u6587\u4EF6\u6570",
                      width: "125"
                    }, {
                      default: l(({ row: t }) => [
                        o("div", null, c(X(t.archiveSizeBytes)), 1),
                        o("div", Ie, c(t.fileCount) + " \u4E2A\u6587\u4EF6", 1)
                      ]),
                      _: 1
                    }),
                    r(f, {
                      label: "\u5F52\u6863\u72B6\u6001",
                      width: "90"
                    }, {
                      default: l(({ row: t }) => [
                        r(k, {
                          type: t.hasValidArchive ? "success" : "danger",
                          size: "small"
                        }, {
                          default: l(() => [
                            p(c(t.hasValidArchive ? "\u53EF\u7528" : "\u7F3A\u5931"), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type"
                        ])
                      ]),
                      _: 1
                    }),
                    r(f, {
                      label: "\u64CD\u4F5C",
                      width: "105",
                      fixed: "right"
                    }, {
                      default: l(({ row: t }) => [
                        r(n, {
                          type: "warning",
                          size: "small",
                          link: "",
                          disabled: !t.hasValidArchive || P.value && _.value !== t.backupId,
                          loading: _.value === t.backupId,
                          onClick: (H) => Z(t)
                        }, {
                          default: l(() => [
                            p(" \u4E00\u952E\u56DE\u6EDA ")
                          ]),
                          _: 2
                        }, 1032, [
                          "disabled",
                          "loading",
                          "onClick"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }, 8, [
                  "data"
                ])), [
                  [
                    ie,
                    C.value
                  ]
                ]),
                a.value ? (i(), b("div", $e, [
                  o("div", Ve, [
                    o("div", Me, [
                      p(" \u5B9E\u65F6\u56DE\u6EDA\u8FDB\u5EA6 "),
                      z.value ? (i(), b("span", ze, " \uFF08\u6BCF\u79D2\u81EA\u52A8\u5237\u65B0\uFF0C\u5173\u95ED\u62BD\u5C49\u540E\u540E\u53F0\u7EE7\u7EED\u6267\u884C\uFF09 ")) : v("", true)
                    ]),
                    o("div", Pe, [
                      r(k, {
                        type: (_b2 = (_a2 = R[a.value.status]) == null ? void 0 : _a2.type) != null ? _b2 : "info",
                        size: "small"
                      }, {
                        default: l(() => {
                          var _a3, _b3;
                          return [
                            p(c((_b3 = (_a3 = R[a.value.status]) == null ? void 0 : _a3.label) != null ? _b3 : a.value.status), 1)
                          ];
                        }),
                        _: 1
                      }, 8, [
                        "type"
                      ]),
                      a.value.status === "HealthChecking" && a.value.healthCheckRemainingSeconds != null ? (i(), d(k, {
                        key: 0,
                        type: "warning",
                        effect: "dark",
                        size: "small"
                      }, {
                        default: l(() => [
                          p(" \u5065\u5EB7\u89C2\u5BDF\u5012\u8BA1\u65F6\uFF1A" + c(a.value.healthCheckRemainingSeconds) + "s / " + c(a.value.healthCheckSeconds) + "s ", 1)
                        ]),
                        _: 1
                      })) : v("", true),
                      o("span", Fe, " \u8017\u65F6 " + c(F(a.value.durationMs)), 1)
                    ])
                  ]),
                  r(te, {
                    active: Q.value,
                    "process-status": G.value,
                    "finish-status": "success",
                    "align-center": "",
                    simple: ""
                  }, {
                    default: l(() => [
                      (i(true), b(j, null, O(K.value, (t) => (i(), d(ee, {
                        key: t.key,
                        title: t.title
                      }, null, 8, [
                        "title"
                      ]))), 128))
                    ]),
                    _: 1
                  }, 8, [
                    "active",
                    "process-status"
                  ]),
                  a.value.isTerminal ? (i(), d(D, {
                    key: 0,
                    type: a.value.status === "Succeeded" ? "success" : "error",
                    "show-icon": "",
                    closable: false,
                    title: a.value.status === "Succeeded" ? `\u56DE\u6EDA\u6210\u529F\uFF08\u603B\u8017\u65F6 ${F(a.value.durationMs)}\uFF09` : "\u56DE\u6EDA\u6267\u884C\u5931\u8D25",
                    description: a.value.errorMessage || void 0
                  }, null, 8, [
                    "type",
                    "title",
                    "description"
                  ])) : v("", true),
                  a.value.steps.length > 0 ? (i(), d(le, {
                    key: 1
                  }, {
                    default: l(() => [
                      (i(true), b(j, null, O(a.value.steps, (t, H) => (i(), d(ae, {
                        key: H,
                        type: t.isCompleted === false ? "primary" : t.isSuccess ? "success" : "danger",
                        timestamp: `${t.startedAt} \xB7 ${F(t.durationMs)}`
                      }, {
                        default: l(() => [
                          o("div", Ne, [
                            o("span", null, c(t.stepName), 1),
                            r(k, {
                              size: "small",
                              effect: "plain",
                              class: "ml-1.5"
                            }, {
                              default: l(() => [
                                p(c(t.stage), 1)
                              ]),
                              _: 2
                            }, 1024),
                            t.isCompleted === false ? (i(), d(k, {
                              key: 0,
                              size: "small",
                              type: "primary",
                              effect: "light",
                              class: "ml-1.5"
                            }, {
                              default: l(() => [
                                p(" \u6267\u884C\u4E2D ")
                              ]),
                              _: 1
                            })) : v("", true)
                          ]),
                          o("div", De, c(t.message), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "type",
                        "timestamp"
                      ]))), 128))
                    ]),
                    _: 1
                  })) : v("", true),
                  a.value.skippedFiles.length > 0 ? (i(), b("div", Te, [
                    o("div", Ae, " \u4FDD\u7559\u6587\u4EF6\u4FDD\u62A4\u660E\u7EC6\uFF08\u5171 " + c(a.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    r(L, {
                      data: a.value.skippedFiles,
                      size: "small",
                      border: ""
                    }, {
                      default: l(() => [
                        r(f, {
                          label: "\u6587\u4EF6\u8DEF\u5F84",
                          prop: "relativePath",
                          "min-width": "200"
                        }),
                        r(f, {
                          label: "\u5904\u7406\u65B9\u5F0F",
                          prop: "action",
                          width: "160"
                        }, {
                          default: l(({ row: t }) => [
                            r(k, {
                              size: "small",
                              type: "info"
                            }, {
                              default: l(() => [
                                p(c(t.action === "PreservedSkipped" ? "\u5DF2\u8DF3\u8FC7\u4FDD\u62A4\u73B0\u7F51" : t.action), 1)
                              ]),
                              _: 2
                            }, 1024)
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])
                  ])) : v("", true)
                ])) : v("", true)
              ])) : v("", true)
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
  Le as _,
  __tla
};
