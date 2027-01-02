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
import { d as q, q as u, v as J, J as K, A as Q, aN as W, aO as G, L as X, r as f, j as Y, o as c, c as v, b as a, i as s, f as l, S as Z, U as n, g as r, h as p, V as ee, e as E, Q as te, R as se, P as T, a5 as le, w as ae, aA as V, aP as ne, __tla as __tla_0 } from "./index-ppRIOr_2.js";
import { u as I, __tla as __tla_1 } from "./hooks-DYM0fTCy.js";
import { _ as ie, __tla as __tla_2 } from "./LogViewerDrawer.vue_vue_type_script_setup_true_lang-DqCl2xmR.js";
import { _ as oe, __tla as __tla_3 } from "./ConfigDrawer.vue_vue_type_script_setup_true_lang-F_ajel7t.js";
import { g as ce, p as re, __tla as __tla_4 } from "./monitor-DWJAEgB-.js";
import { r as de, __tla as __tla_5 } from "./service-DkHYFQrE.js";
import { __tla as __tla_6 } from "./config-CECDdiRX.js";
import { __tla as __tla_7 } from "./ConfigDiffDialog-CWmcv2fc.js";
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
  })()
]).then(() => __async(void 0, null, function* () {
  let ue, fe, ve, pe, me, _e, ge, ye, be, he, xe, Ce, ke, we, Ne, Se, ze, Ae, Ee, Ie, Me, Re, Be, Te, Ve, De;
  ue = {
    class: "main"
  };
  fe = {
    class: "flex flex-wrap items-center justify-between gap-3"
  };
  ve = {
    class: "flex flex-wrap items-center gap-3"
  };
  pe = {
    class: "flex items-center gap-2"
  };
  me = {
    class: "font-semibold text-sm"
  };
  _e = {
    class: "text-xs text-gray-500"
  };
  ge = {
    class: "text-xs text-gray-500"
  };
  ye = {
    class: "flex flex-wrap items-center gap-3"
  };
  be = {
    class: "flex items-center gap-1.5 text-xs text-gray-600"
  };
  he = l("span", null, "\u81EA\u52A8\u5237\u65B0 (5s)", -1);
  xe = {
    class: "grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3 mb-3"
  };
  Ce = {
    class: "flex items-center justify-between"
  };
  ke = {
    class: "text-xs text-gray-500"
  };
  we = {
    class: "text-2xl font-bold mt-1"
  };
  Ne = l("div", {
    class: "flex items-center justify-between"
  }, [
    l("span", {
      class: "font-semibold"
    }, "\u6258\u7BA1\u670D\u52A1\u5B9E\u65F6\u72B6\u6001\u5FEB\u7167"),
    l("span", {
      class: "text-xs text-gray-400"
    }, " \u53EA\u8BFB\u63A2\u6D4B Windows SCM \u4E0E\u8FDB\u7A0B\u5185\u5B58\uFF0C\u96F6\u5199\u5165\u6743\u9650\u9700\u6C42 ")
  ], -1);
  Se = {
    class: "font-mono font-medium"
  };
  ze = {
    class: "text-xs text-gray-400 truncate"
  };
  Ae = {
    key: 0,
    class: "font-mono"
  };
  Ee = {
    key: 1,
    class: "text-gray-400"
  };
  Ie = {
    key: 1,
    class: "text-gray-400"
  };
  Me = {
    key: 0,
    class: "font-mono"
  };
  Re = {
    key: 1,
    class: "text-gray-400"
  };
  Be = {
    class: "text-xs text-gray-500"
  };
  Te = {
    class: "text-xs text-gray-500"
  };
  Ve = {
    class: "flex items-center gap-1"
  };
  De = 5e3;
  Je = q({
    name: "KeeperMonitor",
    __name: "index",
    setup(Pe) {
      const y = u(false), k = u(false), b = u(true), o = u(null), w = u({}), N = u(false), M = u(null), S = u(false), R = u(null);
      let h = null;
      const x = {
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
      }, D = J(() => {
        var _a, _b, _c, _d, _e2, _f, _g;
        const t = o.value;
        return [
          {
            title: "\u6258\u7BA1\u670D\u52A1\u603B\u6570",
            value: (_a = t == null ? void 0 : t.totalCount) != null ? _a : 0,
            color: "#409EFF",
            bg: "#ecf5ff",
            icon: "ri:server-line"
          },
          {
            title: "\u8FD0\u884C\u4E2D",
            value: (_b = t == null ? void 0 : t.runningCount) != null ? _b : 0,
            color: "#67C23A",
            bg: "#f0f9eb",
            icon: "ri:checkbox-circle-line"
          },
          {
            title: "\u5DF2\u505C\u6B62",
            value: (_c = t == null ? void 0 : t.stoppedCount) != null ? _c : 0,
            color: "#E6A23C",
            bg: "#fdf6ec",
            icon: "ri:pause-circle-line"
          },
          {
            title: "\u672A\u5B89\u88C5",
            value: (_d = t == null ? void 0 : t.notInstalledCount) != null ? _d : 0,
            color: "#909399",
            bg: "#f4f4f5",
            icon: "ri:download-cloud-line"
          },
          {
            title: "\u5F02\u5E38\u6570",
            value: (_e2 = t == null ? void 0 : t.errorCount) != null ? _e2 : 0,
            color: ((_f = t == null ? void 0 : t.errorCount) != null ? _f : 0) > 0 ? "#F56C6C" : "#67C23A",
            bg: ((_g = t == null ? void 0 : t.errorCount) != null ? _g : 0) > 0 ? "#fef0f0" : "#f0f9eb",
            icon: "ri:alert-line"
          }
        ];
      });
      function C() {
        h !== null && (clearInterval(h), h = null);
      }
      function z() {
        C(), b.value && (h = setInterval(() => {
          m(true);
        }, De));
      }
      function m(t = false) {
        return __async(this, null, function* () {
          t || (y.value = true);
          try {
            const i = yield ce();
            o.value = i.data;
          } catch (e) {
          } finally {
            t || (y.value = false);
          }
        });
      }
      function P() {
        return __async(this, null, function* () {
          k.value = true;
          try {
            const t = yield re();
            o.value = t.data, V("\u5168\u91CF\u76D1\u63A7\u5DE1\u68C0\u5DF2\u5B8C\u6210", {
              type: "success"
            });
          } catch (e) {
          } finally {
            k.value = false;
          }
        });
      }
      function $(t) {
        M.value = {
          id: t.serviceId,
          serviceName: t.serviceName,
          displayName: t.displayName
        }, N.value = true;
      }
      function U(t) {
        R.value = {
          id: t.serviceId,
          serviceName: t.serviceName,
          displayName: t.displayName
        }, S.value = true;
      }
      function F(t) {
        return __async(this, null, function* () {
          try {
            yield ne.confirm(`\u786E\u5B9A\u91CD\u542F\u670D\u52A1\u300C${t.serviceName}\u300D\u5417\uFF1F`, "\u786E\u8BA4\u91CD\u542F\u670D\u52A1", {
              confirmButtonText: "\u786E\u8BA4\u91CD\u542F",
              cancelButtonText: "\u53D6\u6D88",
              type: "warning"
            });
          } catch (e) {
            return;
          }
          w.value[t.serviceId] = true;
          try {
            const i = yield de(t.serviceId);
            V(i.data.message || "\u91CD\u542F\u64CD\u4F5C\u5DF2\u5B8C\u6210", {
              type: i.data.isSuccess ? "success" : "error"
            }), yield m(true);
          } catch (e) {
          } finally {
            w.value[t.serviceId] = false;
          }
        });
      }
      return K(b, (t) => {
        t ? z() : C();
      }), Q(() => {
        m(), z();
      }), W(() => {
        m(true), z();
      }), G(() => {
        C();
      }), X(() => {
        C();
      }), (t, i) => {
        const _ = f("el-tag"), j = f("el-switch"), g = f("el-button"), A = f("el-card"), d = f("el-table-column"), L = f("el-tooltip"), O = f("el-table"), H = Y("loading");
        return c(), v("div", ue, [
          a(A, {
            shadow: "never",
            class: "mb-3"
          }, {
            default: s(() => {
              var _a, _b, _c, _d, _e2, _f;
              return [
                l("div", fe, [
                  l("div", ve, [
                    l("div", pe, [
                      l("span", {
                        class: Z([
                          "inline-block w-2.5 h-2.5 rounded-full",
                          ((_a = o.value) == null ? void 0 : _a.engine.isEngineRunning) ? "bg-green-500 animate-pulse" : "bg-red-500"
                        ])
                      }, null, 2),
                      l("span", me, " \u540E\u53F0\u76D1\u63A7\u5F15\u64CE\uFF1A" + n(((_b = o.value) == null ? void 0 : _b.engine.isEngineRunning) ? "\u8FD0\u884C\u4E2D" : "\u672A\u8FD0\u884C"), 1)
                    ]),
                    a(_, {
                      size: "small",
                      effect: "plain"
                    }, {
                      default: s(() => {
                        var _a2, _b2;
                        return [
                          r(" \u5468\u671F " + n((_b2 = (_a2 = o.value) == null ? void 0 : _a2.engine.intervalSeconds) != null ? _b2 : 10) + "s ", 1)
                        ];
                      }),
                      _: 1
                    }),
                    l("span", _e, " \u6700\u8FD1\u5FC3\u8DF3\uFF1A" + n(((_c = o.value) == null ? void 0 : _c.engine.lastHeartbeatTime) || "\u7B49\u5F85\u9996\u8F6E\u5FC3\u8DF3"), 1),
                    l("span", ge, " \u7D2F\u8BA1\u5DE1\u68C0\uFF1A" + n((_e2 = (_d = o.value) == null ? void 0 : _d.engine.totalPollCycles) != null ? _e2 : 0) + " \u8F6E ", 1),
                    ((_f = o.value) == null ? void 0 : _f.nssm) ? (c(), p(_, {
                      key: 0,
                      size: "small",
                      type: o.value.nssm.isAvailable ? "success" : "danger"
                    }, {
                      default: s(() => [
                        r(" NSSM " + n(o.value.nssm.isAvailable ? o.value.nssm.version || "\u53EF\u7528" : "\u672A\u5C31\u7EEA"), 1)
                      ]),
                      _: 1
                    }, 8, [
                      "type"
                    ])) : ee("", true)
                  ]),
                  l("div", ye, [
                    l("div", be, [
                      he,
                      a(j, {
                        modelValue: b.value,
                        "onUpdate:modelValue": i[0] || (i[0] = (e) => b.value = e),
                        size: "small"
                      }, null, 8, [
                        "modelValue"
                      ])
                    ]),
                    a(g, {
                      size: "small",
                      icon: E(I)("ep:refresh"),
                      loading: y.value,
                      onClick: i[1] || (i[1] = (e) => m())
                    }, {
                      default: s(() => [
                        r(" \u5237\u65B0\u5FEB\u7167 ")
                      ]),
                      _: 1
                    }, 8, [
                      "icon",
                      "loading"
                    ]),
                    a(g, {
                      type: "primary",
                      size: "small",
                      icon: E(I)("ri:pulse-line"),
                      loading: k.value,
                      onClick: P
                    }, {
                      default: s(() => [
                        r(" \u7ACB\u5373\u5DE1\u68C0 ")
                      ]),
                      _: 1
                    }, 8, [
                      "icon",
                      "loading"
                    ])
                  ])
                ])
              ];
            }),
            _: 1
          }),
          l("div", xe, [
            (c(true), v(te, null, se(D.value, (e) => (c(), p(A, {
              key: e.title,
              shadow: "hover"
            }, {
              default: s(() => [
                l("div", Ce, [
                  l("div", null, [
                    l("div", ke, n(e.title), 1),
                    l("div", we, n(e.value), 1)
                  ]),
                  l("div", {
                    class: "w-10 h-10 rounded-lg flex items-center justify-center",
                    style: T({
                      backgroundColor: e.bg
                    })
                  }, [
                    (c(), p(le(E(I)(e.icon)), {
                      style: T({
                        color: e.color,
                        fontSize: "20px"
                      })
                    }, null, 8, [
                      "style"
                    ]))
                  ], 4)
                ])
              ]),
              _: 2
            }, 1024))), 128))
          ]),
          a(A, {
            shadow: "never"
          }, {
            header: s(() => [
              Ne
            ]),
            default: s(() => {
              var _a;
              return [
                ae((c(), p(O, {
                  data: ((_a = o.value) == null ? void 0 : _a.services) || [],
                  "row-key": "serviceId",
                  size: "small",
                  "empty-text": "\u6682\u65E0\u6258\u7BA1\u670D\u52A1\uFF0C\u8BF7\u5148\u5728\u670D\u52A1\u7BA1\u7406\u4E2D\u6DFB\u52A0\u670D\u52A1"
                }, {
                  default: s(() => [
                    a(d, {
                      label: "\u670D\u52A1\u540D / \u5C55\u793A\u540D",
                      "min-width": "180"
                    }, {
                      default: s(({ row: e }) => [
                        l("div", Se, n(e.serviceName), 1),
                        l("div", ze, n(e.displayName), 1)
                      ]),
                      _: 1
                    }),
                    a(d, {
                      label: "\u5DE1\u68C0",
                      width: "80",
                      align: "center"
                    }, {
                      default: s(({ row: e }) => [
                        a(_, {
                          size: "small",
                          type: e.monitorEnabled ? "success" : "info",
                          effect: "plain"
                        }, {
                          default: s(() => [
                            r(n(e.monitorEnabled ? "\u5F00\u542F" : "\u5173\u95ED"), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type"
                        ])
                      ]),
                      _: 1
                    }),
                    a(d, {
                      label: "\u5F53\u524D\u72B6\u6001",
                      width: "110",
                      align: "center"
                    }, {
                      default: s(({ row: e }) => {
                        var _a2, _b;
                        return [
                          e.lastError ? (c(), p(L, {
                            key: 0,
                            content: e.lastError,
                            placement: "top"
                          }, {
                            default: s(() => {
                              var _a3, _b2;
                              return [
                                a(_, {
                                  size: "small",
                                  type: (_b2 = (_a3 = x[e.status]) == null ? void 0 : _a3.type) != null ? _b2 : "info"
                                }, {
                                  default: s(() => {
                                    var _a4, _b3;
                                    return [
                                      r(n((_b3 = (_a4 = x[e.status]) == null ? void 0 : _a4.label) != null ? _b3 : e.status), 1)
                                    ];
                                  }),
                                  _: 2
                                }, 1032, [
                                  "type"
                                ])
                              ];
                            }),
                            _: 2
                          }, 1032, [
                            "content"
                          ])) : (c(), p(_, {
                            key: 1,
                            size: "small",
                            type: (_b = (_a2 = x[e.status]) == null ? void 0 : _a2.type) != null ? _b : "info"
                          }, {
                            default: s(() => {
                              var _a3, _b2;
                              return [
                                r(n((_b2 = (_a3 = x[e.status]) == null ? void 0 : _a3.label) != null ? _b2 : e.status), 1)
                              ];
                            }),
                            _: 2
                          }, 1032, [
                            "type"
                          ]))
                        ];
                      }),
                      _: 1
                    }),
                    a(d, {
                      label: "PID",
                      width: "90",
                      align: "center"
                    }, {
                      default: s(({ row: e }) => [
                        e.pid ? (c(), v("span", Ae, n(e.pid), 1)) : (c(), v("span", Ee, "-"))
                      ]),
                      _: 1
                    }),
                    a(d, {
                      label: "\u8FDB\u7A0B\u5B58\u6D3B",
                      width: "95",
                      align: "center"
                    }, {
                      default: s(({ row: e }) => [
                        e.pid ? (c(), p(_, {
                          key: 0,
                          size: "small",
                          type: e.isProcessAlive ? "success" : "danger",
                          effect: "light"
                        }, {
                          default: s(() => [
                            r(n(e.isProcessAlive ? "\u5B58\u6D3B" : "\u5DF2\u9000\u51FA"), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type"
                        ])) : (c(), v("span", Ie, "-"))
                      ]),
                      _: 1
                    }),
                    a(d, {
                      label: "\u5185\u5B58 (MB)",
                      width: "105",
                      align: "right"
                    }, {
                      default: s(({ row: e }) => [
                        e.workingSetMb != null ? (c(), v("span", Me, n(Number(e.workingSetMb).toFixed(1)) + " MB ", 1)) : (c(), v("span", Re, "-"))
                      ]),
                      _: 1
                    }),
                    a(d, {
                      label: "\u6700\u540E\u5DE1\u68C0\u65F6\u95F4",
                      width: "165"
                    }, {
                      default: s(({ row: e }) => [
                        l("span", Be, n(e.lastCheckTime || "\u5C1A\u672A\u5DE1\u68C0"), 1)
                      ]),
                      _: 1
                    }),
                    a(d, {
                      label: "\u6700\u540E\u72B6\u6001\u53D8\u66F4",
                      width: "165"
                    }, {
                      default: s(({ row: e }) => [
                        l("span", Te, n(e.lastStatusChangedTime || "-"), 1)
                      ]),
                      _: 1
                    }),
                    a(d, {
                      label: "\u5FEB\u6377\u64CD\u4F5C",
                      fixed: "right",
                      width: "215"
                    }, {
                      default: s(({ row: e }) => {
                        var _a2;
                        return [
                          l("div", Ve, [
                            a(g, {
                              link: "",
                              type: "primary",
                              size: "small",
                              onClick: (B) => $(e)
                            }, {
                              default: s(() => [
                                r(" \u67E5\u770B\u65E5\u5FD7 ")
                              ]),
                              _: 2
                            }, 1032, [
                              "onClick"
                            ]),
                            a(g, {
                              link: "",
                              type: "primary",
                              size: "small",
                              onClick: (B) => U(e)
                            }, {
                              default: s(() => [
                                r(" \u914D\u7F6E\u7F16\u8F91 ")
                              ]),
                              _: 2
                            }, 1032, [
                              "onClick"
                            ]),
                            a(g, {
                              link: "",
                              type: "warning",
                              size: "small",
                              loading: w.value[e.serviceId],
                              disabled: !((_a2 = o.value) == null ? void 0 : _a2.nssm.isAvailable),
                              onClick: (B) => F(e)
                            }, {
                              default: s(() => [
                                r(" \u91CD\u542F ")
                              ]),
                              _: 2
                            }, 1032, [
                              "loading",
                              "disabled",
                              "onClick"
                            ])
                          ])
                        ];
                      }),
                      _: 1
                    })
                  ]),
                  _: 1
                }, 8, [
                  "data"
                ])), [
                  [
                    H,
                    y.value
                  ]
                ])
              ];
            }),
            _: 1
          }),
          a(ie, {
            visible: N.value,
            "onUpdate:visible": i[2] || (i[2] = (e) => N.value = e),
            service: M.value
          }, null, 8, [
            "visible",
            "service"
          ]),
          a(oe, {
            visible: S.value,
            "onUpdate:visible": i[3] || (i[3] = (e) => S.value = e),
            service: R.value,
            onRestarted: i[4] || (i[4] = (e) => m(true))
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
  Je as default
};
