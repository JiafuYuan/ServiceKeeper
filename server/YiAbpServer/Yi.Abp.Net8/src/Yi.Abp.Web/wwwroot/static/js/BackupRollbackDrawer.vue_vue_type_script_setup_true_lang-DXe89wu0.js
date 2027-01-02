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
import { d as re, v as y, q as g, J as ce, L as de, aO as ue, r as m, j as pe, o as l, h as v, i as s, c as _, f as n, g as u, U as o, V as f, b as r, e as ve, w as fe, Q as q, R as J, aP as me, aA as K, __tla as __tla_0 } from "./index-BB8OL6Yx.js";
import { u as he, __tla as __tla_1 } from "./hooks-BooGY3zH.js";
import { g as ye, a as ge, r as _e, b as ke, f as be, h as xe, e as Se, __tla as __tla_2 } from "./upgrade-D4bY1Zus.js";
let Qe;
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
  let Ce, we, Te, Be, Ie, $e, Me, Ne, ze, Ve, De, Pe, Fe, Ae, Re, Ue, He, Le, Ee, je, We, Oe;
  Ce = {
    key: 0,
    class: "flex flex-col gap-4"
  };
  we = {
    class: "flex flex-wrap items-center justify-between gap-2 p-3 rounded border border-gray-200 dark:border-gray-700 bg-gray-50 dark:bg-gray-800/50"
  };
  Te = {
    class: "flex flex-col gap-1"
  };
  Be = {
    class: "text-xs text-gray-500"
  };
  Ie = {
    class: "font-mono"
  };
  $e = {
    key: 0,
    class: "ml-2"
  };
  Me = n("span", {
    class: "text-xs"
  }, " \u540C\u65F6\u8FD8\u539F\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\uFF08\u9ED8\u8BA4\u4E0D\u8FD8\u539F\u4EE5\u4FDD\u62A4\u73B0\u7F51 appsettings / logs / data\uFF09 ", -1);
  Ne = {
    class: "font-mono font-medium"
  };
  ze = [
    "title"
  ];
  Ve = {
    key: 1,
    class: "text-gray-400"
  };
  De = {
    class: "text-[11px] text-gray-400"
  };
  Pe = {
    key: 2,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  Fe = {
    class: "flex flex-wrap items-center justify-between gap-2"
  };
  Ae = {
    class: "flex flex-wrap items-center gap-2"
  };
  Re = {
    class: "text-sm font-medium"
  };
  Ue = {
    key: 0,
    class: "text-xs font-normal text-blue-500 ml-2"
  };
  He = {
    class: "flex flex-wrap items-center gap-2"
  };
  Le = {
    class: "text-xs text-gray-500"
  };
  Ee = {
    class: "text-xs font-medium"
  };
  je = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  We = {
    key: 2
  };
  Oe = {
    class: "text-xs font-medium text-gray-500 mb-1.5"
  };
  Qe = re({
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
    setup(Q, { emit: G }) {
      const p = Q, F = G, A = y({
        get: () => p.visible,
        set: (e) => F("update:visible", e)
      }), B = g(false), w = g(""), M = g([]), x = g(false), k = g(""), b = g(""), a = g(null), N = g(false);
      let I = null, $ = false;
      const z = y(() => !!k.value || a.value !== null && !a.value.isTerminal), R = y(() => {
        var _a, _b, _c, _d;
        return (_d = (_c = (_a = a.value) == null ? void 0 : _a.deployMode) != null ? _c : (_b = p.service) == null ? void 0 : _b.deployMode) != null ? _d : "WindowsService";
      }), U = y(() => {
        var _a, _b, _c, _d;
        return (_d = (_c = (_a = a.value) == null ? void 0 : _a.healthCheckType) != null ? _c : (_b = p.service) == null ? void 0 : _b.healthCheckType) != null ? _d : "None";
      }), V = y(() => {
        var _a, _b, _c;
        return ye(R.value, (_b = (_a = a.value) == null ? void 0 : _a.operationType) != null ? _b : "Rollback", U.value, (_c = a.value) == null ? void 0 : _c.steps);
      }), H = y(() => {
        var _a;
        return ge(R.value, U.value, (_a = a.value) == null ? void 0 : _a.steps);
      }), X = y(() => _e(a.value, V.value)), Y = y(() => {
        var _a;
        return ke((_a = a.value) == null ? void 0 : _a.status);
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
      function Z(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function D(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function P(e, i) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || i;
      }
      function S() {
        I !== null && (clearInterval(I), I = null), N.value = false, $ = false;
      }
      function E(e, i) {
        return __async(this, null, function* () {
          if (!($ || !e)) {
            $ = true;
            try {
              const c = (yield Se(e)).data;
              a.value = c, c.isTerminal && (S(), k.value = "", c.status === "Succeeded" ? K(`\u670D\u52A1\u300C${c.serviceName}\u300D\u5DF2\u6210\u529F\u56DE\u6EDA\u81F3 ${i}`, {
                type: "success"
              }) : K(c.errorMessage || "\u56DE\u6EDA\u6267\u884C\u5931\u8D25\uFF0C\u8BF7\u67E5\u770B\u6B65\u9AA4\u660E\u7EC6", {
                type: "error"
              }), F("completed", c));
            } catch (d) {
              b.value = P(d, "\u8F6E\u8BE2\u56DE\u6EDA\u8FDB\u5EA6\u5931\u8D25");
            } finally {
              $ = false;
            }
          }
        });
      }
      function ee(e, i) {
        S(), N.value = true, E(e, i), I = setInterval(() => {
          E(e, i);
        }, 1e3);
      }
      function j() {
        return __async(this, null, function* () {
          if (p.service) {
            B.value = true, w.value = "";
            try {
              const e = yield be(p.service.id);
              M.value = e.data || [];
            } catch (e) {
              M.value = [], w.value = P(e, "\u83B7\u53D6\u5386\u53F2\u65E5\u671F\u5907\u4EFD\u5217\u8868\u5931\u8D25");
            } finally {
              B.value = false;
            }
          }
        });
      }
      function te(e) {
        return __async(this, null, function* () {
          var _a, _b, _c;
          if (!p.service || !e.hasValidArchive || z.value) return;
          const i = x.value ? "\u6CE8\u610F\uFF1A\u60A8\u5DF2\u52FE\u9009\u300C\u540C\u65F6\u8FD8\u539F\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\u300D\uFF0C\u5907\u4EFD\u4E2D\u7684\u914D\u7F6E\u5C06\u8986\u76D6\u5F53\u524D\u73B0\u7F51\u914D\u7F6E\uFF01" : "\u9ED8\u8BA4\u4E0D\u8986\u76D6\u73B0\u7F51\u4FDD\u7559\u767D\u540D\u5355\u914D\u7F6E\u6587\u4EF6\uFF08\u5982 appsettings.json / logs / data\uFF09\u3002";
          try {
            yield me.confirm(`\u786E\u5B9A\u5C06\u670D\u52A1\u300C${p.service.serviceName}\u300D\u4E00\u952E\u56DE\u6EDA\u5230\u5386\u53F2\u5907\u4EFD\u300C${e.backupId}\u300D\uFF08\u539F\u7248\u672C\uFF1A${e.version || "\u672A\u8BB0\u5F55"}\uFF09\u5417\uFF1F${i}`, "\u786E\u8BA4\u4E00\u952E\u56DE\u6EDA", {
              confirmButtonText: "\u786E\u8BA4\u4E00\u952E\u56DE\u6EDA",
              cancelButtonText: "\u53D6\u6D88",
              type: x.value ? "error" : "warning"
            });
          } catch (e2) {
            return;
          }
          k.value = e.backupId, b.value = "", a.value = null;
          try {
            const c = (yield xe(p.service.id, {
              backupId: e.backupId,
              restorePreservedFiles: x.value
            })).data, T = (_a = p.service.deployMode) != null ? _a : "WindowsService", C = (_b = p.service.healthCheckType) != null ? _b : "None", h = T === "WebDirectory" && C === "None" ? 0 : (_c = p.service.healthCheckSeconds) != null ? _c : 15;
            a.value = {
              upgradeLogId: c.upgradeLogId,
              serviceId: c.serviceId,
              serviceName: c.serviceName,
              deployMode: T,
              healthCheckType: C,
              operationType: c.operationType,
              status: c.status,
              isTerminal: false,
              currentStageIndex: 0,
              totalStages: V.value.length,
              healthCheckSeconds: h,
              healthCheckRemainingSeconds: null,
              autoRolledBack: false,
              durationMs: 0,
              startedAt: c.startedAt,
              steps: [],
              skippedFiles: []
            }, ee(c.upgradeLogId, e.backupId);
          } catch (d) {
            b.value = P(d, "\u63D0\u4EA4\u5F02\u6B65\u56DE\u6EDA\u4EFB\u52A1\u5931\u8D25"), k.value = "";
          }
        });
      }
      return ce(() => {
        var _a;
        return [
          p.visible,
          (_a = p.service) == null ? void 0 : _a.id
        ];
      }, ([e, i]) => {
        if (!e) {
          S();
          return;
        }
        e && i && (S(), x.value = false, k.value = "", b.value = "", a.value = null, j());
      }), de(() => {
        S();
      }), ue(() => {
        S();
      }), (e, i) => {
        var _a, _b;
        const d = m("el-tag"), c = m("el-checkbox"), T = m("el-button"), C = m("el-alert"), h = m("el-table-column"), W = m("el-table"), ae = m("el-step"), se = m("el-steps"), le = m("el-timeline-item"), ie = m("el-timeline"), oe = m("el-drawer"), ne = pe("loading");
        return l(), v(oe, {
          modelValue: A.value,
          "onUpdate:modelValue": i[3] || (i[3] = (t) => A.value = t),
          title: `\u5386\u53F2\u5907\u4EFD\u56DE\u6EDA \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "780px",
          "destroy-on-close": ""
        }, {
          default: s(() => {
            var _a2, _b2, _c;
            return [
              e.service ? (l(), _("div", Ce, [
                n("div", we, [
                  n("div", Te, [
                    n("div", Be, [
                      u(" \u5907\u4EFD\u5B58\u50A8\u76EE\u5F55\uFF1A"),
                      n("code", Ie, "backups/" + o(e.service.serviceName) + "/<yyyy-MM-dd_HHmmss>/", 1),
                      e.service.deployMode !== "WebDirectory" || e.service.healthCheckType && e.service.healthCheckType !== "None" ? (l(), _("span", $e, [
                        u(" \xB7 \u5065\u5EB7\u89C2\u5BDF\u7A97\u53E3 " + o((_a2 = e.service.healthCheckSeconds) != null ? _a2 : 15) + " \u79D2 ", 1),
                        e.service.healthCheckType && e.service.healthCheckType !== "None" ? (l(), v(d, {
                          key: 0,
                          size: "small",
                          type: "success",
                          effect: "plain",
                          class: "ml-1"
                        }, {
                          default: s(() => [
                            u(o(e.service.healthCheckType) + " \u63A2\u6D3B ", 1)
                          ]),
                          _: 1
                        })) : f("", true)
                      ])) : f("", true)
                    ]),
                    r(c, {
                      modelValue: x.value,
                      "onUpdate:modelValue": i[0] || (i[0] = (t) => x.value = t),
                      disabled: z.value
                    }, {
                      default: s(() => [
                        Me
                      ]),
                      _: 1
                    }, 8, [
                      "modelValue",
                      "disabled"
                    ])
                  ]),
                  r(T, {
                    size: "small",
                    icon: ve(he)("ep:refresh"),
                    loading: B.value,
                    onClick: j
                  }, {
                    default: s(() => [
                      u(" \u5237\u65B0\u5907\u4EFD\u5217\u8868 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ])
                ]),
                w.value ? (l(), v(C, {
                  key: 0,
                  type: "error",
                  "show-icon": "",
                  title: w.value,
                  onClose: i[1] || (i[1] = (t) => w.value = "")
                }, null, 8, [
                  "title"
                ])) : f("", true),
                b.value ? (l(), v(C, {
                  key: 1,
                  type: "error",
                  "show-icon": "",
                  title: b.value,
                  onClose: i[2] || (i[2] = (t) => b.value = "")
                }, null, 8, [
                  "title"
                ])) : f("", true),
                fe((l(), v(W, {
                  data: M.value,
                  border: "",
                  size: "small",
                  "empty-text": "\u6682\u65E0\u5386\u53F2\u65E5\u671F\u5907\u4EFD\uFF0C\u9996\u6B21\u6267\u884C\u5347\u7EA7\u65F6\u5C06\u81EA\u52A8\u751F\u6210"
                }, {
                  default: s(() => [
                    r(h, {
                      label: "\u5907\u4EFD\u6807\u8BC6 (\u65E5\u671F\u65F6\u95F4)",
                      prop: "backupId",
                      "min-width": "180"
                    }, {
                      default: s(({ row: t }) => [
                        n("div", Ne, o(t.backupId), 1),
                        n("div", {
                          class: "text-[11px] text-gray-400 truncate",
                          title: t.relativePath
                        }, o(t.relativePath), 9, ze)
                      ]),
                      _: 1
                    }),
                    r(h, {
                      label: "\u5907\u4EFD\u65F6\u95F4",
                      prop: "createdAt",
                      width: "165"
                    }),
                    r(h, {
                      label: "\u539F\u7248\u672C",
                      prop: "version",
                      width: "100"
                    }, {
                      default: s(({ row: t }) => [
                        t.version ? (l(), v(d, {
                          key: 0,
                          size: "small",
                          effect: "plain"
                        }, {
                          default: s(() => [
                            u(o(t.version), 1)
                          ]),
                          _: 2
                        }, 1024)) : (l(), _("span", Ve, "-"))
                      ]),
                      _: 1
                    }),
                    r(h, {
                      label: "\u5927\u5C0F / \u6587\u4EF6\u6570",
                      width: "125"
                    }, {
                      default: s(({ row: t }) => [
                        n("div", null, o(Z(t.archiveSizeBytes)), 1),
                        n("div", De, o(t.fileCount) + " \u4E2A\u6587\u4EF6", 1)
                      ]),
                      _: 1
                    }),
                    r(h, {
                      label: "\u5F52\u6863\u72B6\u6001",
                      width: "90"
                    }, {
                      default: s(({ row: t }) => [
                        r(d, {
                          type: t.hasValidArchive ? "success" : "danger",
                          size: "small"
                        }, {
                          default: s(() => [
                            u(o(t.hasValidArchive ? "\u53EF\u7528" : "\u7F3A\u5931"), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type"
                        ])
                      ]),
                      _: 1
                    }),
                    r(h, {
                      label: "\u64CD\u4F5C",
                      width: "105",
                      fixed: "right"
                    }, {
                      default: s(({ row: t }) => [
                        r(T, {
                          type: "warning",
                          size: "small",
                          link: "",
                          disabled: !t.hasValidArchive || z.value && k.value !== t.backupId,
                          loading: k.value === t.backupId,
                          onClick: (O) => te(t)
                        }, {
                          default: s(() => [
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
                    ne,
                    B.value
                  ]
                ]),
                a.value ? (l(), _("div", Pe, [
                  n("div", Fe, [
                    n("div", Ae, [
                      n("div", Re, [
                        u(" \u5B9E\u65F6\u56DE\u6EDA\u8FDB\u5EA6 "),
                        N.value ? (l(), _("span", Ue, " \uFF08\u6BCF\u79D2\u81EA\u52A8\u5237\u65B0\uFF0C\u5173\u95ED\u62BD\u5C49\u540E\u540E\u53F0\u7EE7\u7EED\u6267\u884C\uFF09 ")) : f("", true)
                      ]),
                      H.value ? (l(), v(d, {
                        key: 0,
                        size: "small",
                        type: "info",
                        effect: "plain"
                      }, {
                        default: s(() => [
                          u(o(H.value), 1)
                        ]),
                        _: 1
                      })) : f("", true)
                    ]),
                    n("div", He, [
                      r(d, {
                        type: (_c = (_b2 = L[a.value.status]) == null ? void 0 : _b2.type) != null ? _c : "info",
                        size: "small"
                      }, {
                        default: s(() => {
                          var _a3, _b3;
                          return [
                            u(o((_b3 = (_a3 = L[a.value.status]) == null ? void 0 : _a3.label) != null ? _b3 : a.value.status), 1)
                          ];
                        }),
                        _: 1
                      }, 8, [
                        "type"
                      ]),
                      a.value.status === "HealthChecking" && a.value.healthCheckRemainingSeconds != null ? (l(), v(d, {
                        key: 0,
                        type: "warning",
                        effect: "dark",
                        size: "small"
                      }, {
                        default: s(() => [
                          u(" \u5065\u5EB7\u89C2\u5BDF\u5012\u8BA1\u65F6\uFF1A" + o(a.value.healthCheckRemainingSeconds) + "s / " + o(a.value.healthCheckSeconds) + "s ", 1)
                        ]),
                        _: 1
                      })) : f("", true),
                      n("span", Le, " \u8017\u65F6 " + o(D(a.value.durationMs)), 1)
                    ])
                  ]),
                  r(se, {
                    active: X.value,
                    "process-status": Y.value,
                    "finish-status": "success",
                    "align-center": "",
                    simple: ""
                  }, {
                    default: s(() => [
                      (l(true), _(q, null, J(V.value, (t) => (l(), v(ae, {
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
                  a.value.isTerminal ? (l(), v(C, {
                    key: 0,
                    type: a.value.status === "Succeeded" ? "success" : "error",
                    "show-icon": "",
                    closable: false,
                    title: a.value.status === "Succeeded" ? `\u56DE\u6EDA\u6210\u529F\uFF08\u603B\u8017\u65F6 ${D(a.value.durationMs)}\uFF09` : "\u56DE\u6EDA\u6267\u884C\u5931\u8D25",
                    description: a.value.errorMessage || void 0
                  }, null, 8, [
                    "type",
                    "title",
                    "description"
                  ])) : f("", true),
                  a.value.steps.length > 0 ? (l(), v(ie, {
                    key: 1
                  }, {
                    default: s(() => [
                      (l(true), _(q, null, J(a.value.steps, (t, O) => (l(), v(le, {
                        key: O,
                        type: t.isCompleted === false ? "primary" : t.isSuccess ? "success" : "danger",
                        timestamp: `${t.startedAt} \xB7 ${D(t.durationMs)}`
                      }, {
                        default: s(() => [
                          n("div", Ee, [
                            n("span", null, o(t.stepName), 1),
                            r(d, {
                              size: "small",
                              effect: "plain",
                              class: "ml-1.5"
                            }, {
                              default: s(() => [
                                u(o(t.stage), 1)
                              ]),
                              _: 2
                            }, 1024),
                            t.isCompleted === false ? (l(), v(d, {
                              key: 0,
                              size: "small",
                              type: "primary",
                              effect: "light",
                              class: "ml-1.5"
                            }, {
                              default: s(() => [
                                u(" \u6267\u884C\u4E2D ")
                              ]),
                              _: 1
                            })) : f("", true)
                          ]),
                          n("div", je, o(t.message), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "type",
                        "timestamp"
                      ]))), 128))
                    ]),
                    _: 1
                  })) : f("", true),
                  a.value.skippedFiles.length > 0 ? (l(), _("div", We, [
                    n("div", Oe, " \u4FDD\u7559\u6587\u4EF6\u4FDD\u62A4\u660E\u7EC6\uFF08\u5171 " + o(a.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    r(W, {
                      data: a.value.skippedFiles,
                      size: "small",
                      border: ""
                    }, {
                      default: s(() => [
                        r(h, {
                          label: "\u6587\u4EF6\u8DEF\u5F84",
                          prop: "relativePath",
                          "min-width": "200"
                        }),
                        r(h, {
                          label: "\u5904\u7406\u65B9\u5F0F",
                          prop: "action",
                          width: "160"
                        }, {
                          default: s(({ row: t }) => [
                            r(d, {
                              size: "small",
                              type: "info"
                            }, {
                              default: s(() => [
                                u(o(t.action === "PreservedSkipped" ? "\u5DF2\u8DF3\u8FC7\u4FDD\u62A4\u73B0\u7F51" : t.action), 1)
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
                  ])) : f("", true)
                ])) : f("", true)
              ])) : f("", true)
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
  Qe as _,
  __tla
};
