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
import { d as ne, v as b, q as _, J as re, L as ce, aO as de, r as p, j as ue, o as i, h as d, i as l, c as x, f as o, g as u, U as r, b as c, e as pe, V as v, w as ve, Q as W, R as q, aP as me, aA as J, __tla as __tla_0 } from "./index-ppRIOr_2.js";
import { u as fe, __tla as __tla_1 } from "./hooks-DYM0fTCy.js";
import { g as ge, a as _e, r as ye, b as he, f as ke, h as be, e as xe, __tla as __tla_2 } from "./upgrade-BlF_KtXH.js";
let Je;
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
  let Se, we, Be, Ie, $e, Ce, Me, Ve, ze, Ne, Pe, Fe, Te, Ae, De, Re, Ue, Le, Ee, je, He;
  Se = {
    key: 0,
    class: "flex flex-col gap-4"
  };
  we = {
    class: "flex flex-wrap items-center justify-between gap-2 p-3 rounded border border-gray-200 dark:border-gray-700 bg-gray-50 dark:bg-gray-800/50"
  };
  Be = {
    class: "flex flex-col gap-1"
  };
  Ie = {
    class: "text-xs text-gray-500"
  };
  $e = {
    class: "font-mono"
  };
  Ce = o("span", {
    class: "text-xs"
  }, " \u540C\u65F6\u8FD8\u539F\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\uFF08\u9ED8\u8BA4\u4E0D\u8FD8\u539F\u4EE5\u4FDD\u62A4\u73B0\u7F51 appsettings / logs / data\uFF09 ", -1);
  Me = {
    class: "font-mono font-medium"
  };
  Ve = [
    "title"
  ];
  ze = {
    key: 1,
    class: "text-gray-400"
  };
  Ne = {
    class: "text-[11px] text-gray-400"
  };
  Pe = {
    key: 2,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  Fe = {
    class: "flex flex-wrap items-center justify-between gap-2"
  };
  Te = {
    class: "flex flex-wrap items-center gap-2"
  };
  Ae = {
    class: "text-sm font-medium"
  };
  De = {
    key: 0,
    class: "text-xs font-normal text-blue-500 ml-2"
  };
  Re = {
    class: "flex flex-wrap items-center gap-2"
  };
  Ue = {
    class: "text-xs text-gray-500"
  };
  Le = {
    class: "text-xs font-medium"
  };
  Ee = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  je = {
    key: 2
  };
  He = {
    class: "text-xs font-medium text-gray-500 mb-1.5"
  };
  Je = ne({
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
    setup(K, { emit: Q }) {
      const m = K, A = Q, D = b({
        get: () => m.visible,
        set: (e) => A("update:visible", e)
      }), I = _(false), B = _(""), M = _([]), S = _(false), y = _(""), h = _(""), a = _(null), V = _(false);
      let $ = null, C = false;
      const z = b(() => !!y.value || a.value !== null && !a.value.isTerminal), R = b(() => {
        var _a, _b, _c, _d;
        return (_d = (_c = (_a = a.value) == null ? void 0 : _a.deployMode) != null ? _c : (_b = m.service) == null ? void 0 : _b.deployMode) != null ? _d : "WindowsService";
      }), N = b(() => {
        var _a, _b;
        return ge(R.value, (_b = (_a = a.value) == null ? void 0 : _a.operationType) != null ? _b : "Rollback");
      }), U = b(() => _e(R.value)), G = b(() => ye(a.value, N.value)), X = b(() => {
        var _a;
        return he((_a = a.value) == null ? void 0 : _a.status);
      }), L = {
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
      function Y(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function P(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function F(e, s) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || s;
      }
      function w() {
        $ !== null && (clearInterval($), $ = null), V.value = false, C = false;
      }
      function E(e, s) {
        return __async(this, null, function* () {
          if (!(C || !e)) {
            C = true;
            try {
              const n = (yield xe(e)).data;
              a.value = n, n.isTerminal && (w(), y.value = "", n.status === "Succeeded" ? J(`\u670D\u52A1\u300C${n.serviceName}\u300D\u5DF2\u6210\u529F\u56DE\u6EDA\u81F3 ${s}`, {
                type: "success"
              }) : J(n.errorMessage || "\u56DE\u6EDA\u6267\u884C\u5931\u8D25\uFF0C\u8BF7\u67E5\u770B\u6B65\u9AA4\u660E\u7EC6", {
                type: "error"
              }), A("completed", n));
            } catch (k) {
              h.value = F(k, "\u8F6E\u8BE2\u56DE\u6EDA\u8FDB\u5EA6\u5931\u8D25");
            } finally {
              C = false;
            }
          }
        });
      }
      function Z(e, s) {
        w(), V.value = true, E(e, s), $ = setInterval(() => {
          E(e, s);
        }, 1e3);
      }
      function j() {
        return __async(this, null, function* () {
          if (m.service) {
            I.value = true, B.value = "";
            try {
              const e = yield ke(m.service.id);
              M.value = e.data || [];
            } catch (e) {
              M.value = [], B.value = F(e, "\u83B7\u53D6\u5386\u53F2\u65E5\u671F\u5907\u4EFD\u5217\u8868\u5931\u8D25");
            } finally {
              I.value = false;
            }
          }
        });
      }
      function ee(e) {
        return __async(this, null, function* () {
          var _a;
          if (!m.service || !e.hasValidArchive || z.value) return;
          const s = S.value ? "\u6CE8\u610F\uFF1A\u60A8\u5DF2\u52FE\u9009\u300C\u540C\u65F6\u8FD8\u539F\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\u300D\uFF0C\u5907\u4EFD\u4E2D\u7684\u914D\u7F6E\u5C06\u8986\u76D6\u5F53\u524D\u73B0\u7F51\u914D\u7F6E\uFF01" : "\u9ED8\u8BA4\u4E0D\u8986\u76D6\u73B0\u7F51\u4FDD\u7559\u767D\u540D\u5355\u914D\u7F6E\u6587\u4EF6\uFF08\u5982 appsettings.json / logs / data\uFF09\u3002";
          try {
            yield me.confirm(`\u786E\u5B9A\u5C06\u670D\u52A1\u300C${m.service.serviceName}\u300D\u4E00\u952E\u56DE\u6EDA\u5230\u5386\u53F2\u5907\u4EFD\u300C${e.backupId}\u300D\uFF08\u539F\u7248\u672C\uFF1A${e.version || "\u672A\u8BB0\u5F55"}\uFF09\u5417\uFF1F${s}`, "\u786E\u8BA4\u4E00\u952E\u56DE\u6EDA", {
              confirmButtonText: "\u786E\u8BA4\u4E00\u952E\u56DE\u6EDA",
              cancelButtonText: "\u53D6\u6D88",
              type: S.value ? "error" : "warning"
            });
          } catch (e2) {
            return;
          }
          y.value = e.backupId, h.value = "", a.value = null;
          try {
            const n = (yield be(m.service.id, {
              backupId: e.backupId,
              restorePreservedFiles: S.value
            })).data;
            a.value = {
              upgradeLogId: n.upgradeLogId,
              serviceId: n.serviceId,
              serviceName: n.serviceName,
              deployMode: (_a = m.service.deployMode) != null ? _a : "WindowsService",
              operationType: n.operationType,
              status: n.status,
              isTerminal: false,
              currentStageIndex: 0,
              totalStages: N.value.length,
              healthCheckSeconds: 0,
              healthCheckRemainingSeconds: null,
              autoRolledBack: false,
              durationMs: 0,
              startedAt: n.startedAt,
              steps: [],
              skippedFiles: []
            }, Z(n.upgradeLogId, e.backupId);
          } catch (k) {
            h.value = F(k, "\u63D0\u4EA4\u5F02\u6B65\u56DE\u6EDA\u4EFB\u52A1\u5931\u8D25"), y.value = "";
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
          w();
          return;
        }
        e && s && (w(), S.value = false, y.value = "", h.value = "", a.value = null, j());
      }), ce(() => {
        w();
      }), de(() => {
        w();
      }), (e, s) => {
        var _a, _b;
        const k = p("el-checkbox"), n = p("el-button"), T = p("el-alert"), f = p("el-table-column"), g = p("el-tag"), H = p("el-table"), te = p("el-step"), ae = p("el-steps"), le = p("el-timeline-item"), se = p("el-timeline"), ie = p("el-drawer"), oe = ue("loading");
        return i(), d(ie, {
          modelValue: D.value,
          "onUpdate:modelValue": s[3] || (s[3] = (t) => D.value = t),
          title: `\u5386\u53F2\u5907\u4EFD\u56DE\u6EDA \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "780px",
          "destroy-on-close": ""
        }, {
          default: l(() => {
            var _a2, _b2;
            return [
              e.service ? (i(), x("div", Se, [
                o("div", we, [
                  o("div", Be, [
                    o("div", Ie, [
                      u(" \u5907\u4EFD\u5B58\u50A8\u76EE\u5F55\uFF1A"),
                      o("code", $e, "backups/" + r(e.service.serviceName) + "/<yyyy-MM-dd_HHmmss>/", 1)
                    ]),
                    c(k, {
                      modelValue: S.value,
                      "onUpdate:modelValue": s[0] || (s[0] = (t) => S.value = t),
                      disabled: z.value
                    }, {
                      default: l(() => [
                        Ce
                      ]),
                      _: 1
                    }, 8, [
                      "modelValue",
                      "disabled"
                    ])
                  ]),
                  c(n, {
                    size: "small",
                    icon: pe(fe)("ep:refresh"),
                    loading: I.value,
                    onClick: j
                  }, {
                    default: l(() => [
                      u(" \u5237\u65B0\u5907\u4EFD\u5217\u8868 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ])
                ]),
                B.value ? (i(), d(T, {
                  key: 0,
                  type: "error",
                  "show-icon": "",
                  title: B.value,
                  onClose: s[1] || (s[1] = (t) => B.value = "")
                }, null, 8, [
                  "title"
                ])) : v("", true),
                h.value ? (i(), d(T, {
                  key: 1,
                  type: "error",
                  "show-icon": "",
                  title: h.value,
                  onClose: s[2] || (s[2] = (t) => h.value = "")
                }, null, 8, [
                  "title"
                ])) : v("", true),
                ve((i(), d(H, {
                  data: M.value,
                  border: "",
                  size: "small",
                  "empty-text": "\u6682\u65E0\u5386\u53F2\u65E5\u671F\u5907\u4EFD\uFF0C\u9996\u6B21\u6267\u884C\u5347\u7EA7\u65F6\u5C06\u81EA\u52A8\u751F\u6210"
                }, {
                  default: l(() => [
                    c(f, {
                      label: "\u5907\u4EFD\u6807\u8BC6 (\u65E5\u671F\u65F6\u95F4)",
                      prop: "backupId",
                      "min-width": "180"
                    }, {
                      default: l(({ row: t }) => [
                        o("div", Me, r(t.backupId), 1),
                        o("div", {
                          class: "text-[11px] text-gray-400 truncate",
                          title: t.relativePath
                        }, r(t.relativePath), 9, Ve)
                      ]),
                      _: 1
                    }),
                    c(f, {
                      label: "\u5907\u4EFD\u65F6\u95F4",
                      prop: "createdAt",
                      width: "165"
                    }),
                    c(f, {
                      label: "\u539F\u7248\u672C",
                      prop: "version",
                      width: "100"
                    }, {
                      default: l(({ row: t }) => [
                        t.version ? (i(), d(g, {
                          key: 0,
                          size: "small",
                          effect: "plain"
                        }, {
                          default: l(() => [
                            u(r(t.version), 1)
                          ]),
                          _: 2
                        }, 1024)) : (i(), x("span", ze, "-"))
                      ]),
                      _: 1
                    }),
                    c(f, {
                      label: "\u5927\u5C0F / \u6587\u4EF6\u6570",
                      width: "125"
                    }, {
                      default: l(({ row: t }) => [
                        o("div", null, r(Y(t.archiveSizeBytes)), 1),
                        o("div", Ne, r(t.fileCount) + " \u4E2A\u6587\u4EF6", 1)
                      ]),
                      _: 1
                    }),
                    c(f, {
                      label: "\u5F52\u6863\u72B6\u6001",
                      width: "90"
                    }, {
                      default: l(({ row: t }) => [
                        c(g, {
                          type: t.hasValidArchive ? "success" : "danger",
                          size: "small"
                        }, {
                          default: l(() => [
                            u(r(t.hasValidArchive ? "\u53EF\u7528" : "\u7F3A\u5931"), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type"
                        ])
                      ]),
                      _: 1
                    }),
                    c(f, {
                      label: "\u64CD\u4F5C",
                      width: "105",
                      fixed: "right"
                    }, {
                      default: l(({ row: t }) => [
                        c(n, {
                          type: "warning",
                          size: "small",
                          link: "",
                          disabled: !t.hasValidArchive || z.value && y.value !== t.backupId,
                          loading: y.value === t.backupId,
                          onClick: (O) => ee(t)
                        }, {
                          default: l(() => [
                            u(" \u4E00\u952E\u56DE\u6EDA ")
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
                    oe,
                    I.value
                  ]
                ]),
                a.value ? (i(), x("div", Pe, [
                  o("div", Fe, [
                    o("div", Te, [
                      o("div", Ae, [
                        u(" \u5B9E\u65F6\u56DE\u6EDA\u8FDB\u5EA6 "),
                        V.value ? (i(), x("span", De, " \uFF08\u6BCF\u79D2\u81EA\u52A8\u5237\u65B0\uFF0C\u5173\u95ED\u62BD\u5C49\u540E\u540E\u53F0\u7EE7\u7EED\u6267\u884C\uFF09 ")) : v("", true)
                      ]),
                      U.value ? (i(), d(g, {
                        key: 0,
                        size: "small",
                        type: "info",
                        effect: "plain"
                      }, {
                        default: l(() => [
                          u(r(U.value), 1)
                        ]),
                        _: 1
                      })) : v("", true)
                    ]),
                    o("div", Re, [
                      c(g, {
                        type: (_b2 = (_a2 = L[a.value.status]) == null ? void 0 : _a2.type) != null ? _b2 : "info",
                        size: "small"
                      }, {
                        default: l(() => {
                          var _a3, _b3;
                          return [
                            u(r((_b3 = (_a3 = L[a.value.status]) == null ? void 0 : _a3.label) != null ? _b3 : a.value.status), 1)
                          ];
                        }),
                        _: 1
                      }, 8, [
                        "type"
                      ]),
                      a.value.status === "HealthChecking" && a.value.healthCheckRemainingSeconds != null ? (i(), d(g, {
                        key: 0,
                        type: "warning",
                        effect: "dark",
                        size: "small"
                      }, {
                        default: l(() => [
                          u(" \u5065\u5EB7\u89C2\u5BDF\u5012\u8BA1\u65F6\uFF1A" + r(a.value.healthCheckRemainingSeconds) + "s / " + r(a.value.healthCheckSeconds) + "s ", 1)
                        ]),
                        _: 1
                      })) : v("", true),
                      o("span", Ue, " \u8017\u65F6 " + r(P(a.value.durationMs)), 1)
                    ])
                  ]),
                  c(ae, {
                    active: G.value,
                    "process-status": X.value,
                    "finish-status": "success",
                    "align-center": "",
                    simple: ""
                  }, {
                    default: l(() => [
                      (i(true), x(W, null, q(N.value, (t) => (i(), d(te, {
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
                  a.value.isTerminal ? (i(), d(T, {
                    key: 0,
                    type: a.value.status === "Succeeded" ? "success" : "error",
                    "show-icon": "",
                    closable: false,
                    title: a.value.status === "Succeeded" ? `\u56DE\u6EDA\u6210\u529F\uFF08\u603B\u8017\u65F6 ${P(a.value.durationMs)}\uFF09` : "\u56DE\u6EDA\u6267\u884C\u5931\u8D25",
                    description: a.value.errorMessage || void 0
                  }, null, 8, [
                    "type",
                    "title",
                    "description"
                  ])) : v("", true),
                  a.value.steps.length > 0 ? (i(), d(se, {
                    key: 1
                  }, {
                    default: l(() => [
                      (i(true), x(W, null, q(a.value.steps, (t, O) => (i(), d(le, {
                        key: O,
                        type: t.isCompleted === false ? "primary" : t.isSuccess ? "success" : "danger",
                        timestamp: `${t.startedAt} \xB7 ${P(t.durationMs)}`
                      }, {
                        default: l(() => [
                          o("div", Le, [
                            o("span", null, r(t.stepName), 1),
                            c(g, {
                              size: "small",
                              effect: "plain",
                              class: "ml-1.5"
                            }, {
                              default: l(() => [
                                u(r(t.stage), 1)
                              ]),
                              _: 2
                            }, 1024),
                            t.isCompleted === false ? (i(), d(g, {
                              key: 0,
                              size: "small",
                              type: "primary",
                              effect: "light",
                              class: "ml-1.5"
                            }, {
                              default: l(() => [
                                u(" \u6267\u884C\u4E2D ")
                              ]),
                              _: 1
                            })) : v("", true)
                          ]),
                          o("div", Ee, r(t.message), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "type",
                        "timestamp"
                      ]))), 128))
                    ]),
                    _: 1
                  })) : v("", true),
                  a.value.skippedFiles.length > 0 ? (i(), x("div", je, [
                    o("div", He, " \u4FDD\u7559\u6587\u4EF6\u4FDD\u62A4\u660E\u7EC6\uFF08\u5171 " + r(a.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    c(H, {
                      data: a.value.skippedFiles,
                      size: "small",
                      border: ""
                    }, {
                      default: l(() => [
                        c(f, {
                          label: "\u6587\u4EF6\u8DEF\u5F84",
                          prop: "relativePath",
                          "min-width": "200"
                        }),
                        c(f, {
                          label: "\u5904\u7406\u65B9\u5F0F",
                          prop: "action",
                          width: "160"
                        }, {
                          default: l(({ row: t }) => [
                            c(g, {
                              size: "small",
                              type: "info"
                            }, {
                              default: l(() => [
                                u(r(t.action === "PreservedSkipped" ? "\u5DF2\u8DF3\u8FC7\u4FDD\u62A4\u73B0\u7F51" : t.action), 1)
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
  Je as _,
  __tla
};
