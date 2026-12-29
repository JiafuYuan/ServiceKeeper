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
import { d as T, u as K, q as S, v as A, A as L, w as U, c as f, h as x, V as z, b as s, i as t, r as d, j as W, o as u, Q as R, R as D, e as r, f as o, U as a, P as E, a5 as H, g as c, __tla as __tla_0 } from "./index-jC7VGbWw.js";
import { u as y, __tla as __tla_1 } from "./hooks-DDqK26S9.js";
import { g as Q, p as q, __tla as __tla_2 } from "./monitor-CNONfqkY.js";
let Se;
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
  let J, G, X, Y, Z, ee, te, se, ne, le, oe, ae, ie, re, ce, ue, de, pe, _e, ve, me, fe, ge, be, ye;
  J = {
    class: "p-1"
  };
  G = {
    class: "flex items-center justify-between"
  };
  X = {
    class: "text-sm text-gray-500"
  };
  Y = {
    class: "text-3xl font-bold mt-2 mb-1"
  };
  Z = {
    class: "text-xs text-gray-400"
  };
  ee = {
    class: "flex items-center justify-between"
  };
  te = o("span", {
    class: "font-semibold"
  }, "\u8FD0\u884C\u5F15\u64CE\u4E0E\u72B6\u6001\u5206\u5E03", -1);
  se = {
    class: "flex items-center gap-2"
  };
  ne = {
    class: "ml-2 text-xs text-gray-500"
  };
  le = {
    class: "ml-2 text-xs text-gray-500"
  };
  oe = {
    class: "font-mono text-xs break-all"
  };
  ae = {
    class: "grid grid-cols-1 sm:grid-cols-2 gap-3"
  };
  ie = {
    class: "flex justify-between text-xs mb-1"
  };
  re = {
    class: "text-gray-600"
  };
  ce = {
    class: "font-mono text-gray-500"
  };
  ue = o("span", {
    class: "font-semibold"
  }, "\u5FEB\u6377\u5165\u53E3", -1);
  de = {
    class: "grid grid-cols-2 gap-3"
  };
  pe = o("div", {
    class: "mt-4 p-3 rounded bg-gray-50 dark:bg-gray-800 text-xs text-gray-500 leading-6"
  }, " ServiceKeeper \u57FA\u4E8E SQLite\uFF08WAL \u6A21\u5F0F\uFF09\u4E0E NSSM \u6784\u5EFA\uFF0C\u652F\u6301\u5728\u7EBF\u914D\u7F6E\u6587\u4EF6\u5B89\u5168\u7F16\u8F91\uFF08JSON \u6821\u9A8C\u4E0E\u81EA\u52A8 .bak \u5907\u4EFD\uFF09\u3001\u53EA\u8BFB Windows SCM \u8FDB\u7A0B\u76D1\u63A7\u4E0E\u5B9E\u65F6\u65E5\u5FD7\u6D41\u62C9\u53D6\u3002 ", -1);
  _e = {
    class: "flex items-center justify-between"
  };
  ve = o("span", {
    class: "font-semibold"
  }, "\u6258\u7BA1\u670D\u52A1\u5B9E\u65F6\u72B6\u6001\u4E00\u89C8", -1);
  me = {
    class: "flex items-center gap-3"
  };
  fe = {
    key: 0,
    class: "font-mono"
  };
  ge = {
    key: 1,
    class: "text-gray-400"
  };
  be = {
    key: 0,
    class: "font-mono"
  };
  ye = {
    key: 1,
    class: "text-gray-400"
  };
  Se = T({
    name: "Welcome",
    __name: "index",
    setup(he) {
      const g = K(), w = S(false), k = S(false), n = S(null), N = {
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
      }, I = A(() => {
        var _a, _b, _c, _d, _e2, _f, _g;
        const l = n.value, i = (_a = l == null ? void 0 : l.totalCount) != null ? _a : 0, p = (_b = l == null ? void 0 : l.runningCount) != null ? _b : 0, _ = ((_c = l == null ? void 0 : l.stoppedCount) != null ? _c : 0) + ((_d = l == null ? void 0 : l.notInstalledCount) != null ? _d : 0), v = (_e2 = l == null ? void 0 : l.errorCount) != null ? _e2 : 0;
        return [
          {
            title: "\u6258\u7BA1\u670D\u52A1\u603B\u6570",
            value: i,
            sub: "\u5DF2\u5728 ServiceKeeper \u7EB3\u7BA1",
            icon: "ri:server-line",
            color: "#409EFF",
            bg: "#ecf5ff",
            to: "/keeper/services"
          },
          {
            title: "\u8FD0\u884C\u4E2D\u670D\u52A1",
            value: p,
            sub: "\u5B9E\u65F6\u76D1\u63A7\u72B6\u6001\u4E3A Running",
            icon: "ri:checkbox-circle-line",
            color: "#67C23A",
            bg: "#f0f9eb",
            to: "/keeper/monitor"
          },
          {
            title: "\u5DF2\u505C\u6B62 / \u672A\u5B89\u88C5",
            value: _,
            sub: `\u5DF2\u505C\u6B62 ${(_f = l == null ? void 0 : l.stoppedCount) != null ? _f : 0} \xB7 \u672A\u5B89\u88C5 ${(_g = l == null ? void 0 : l.notInstalledCount) != null ? _g : 0}`,
            icon: "ri:pause-circle-line",
            color: "#E6A23C",
            bg: "#fdf6ec",
            to: "/keeper/services"
          },
          {
            title: "\u5F02\u5E38\u72B6\u6001\u670D\u52A1",
            value: v,
            sub: v === 0 ? "\u5F53\u524D\u65E0\u5F02\u5E38\u670D\u52A1" : "\u8BF7\u524D\u5F80\u8FD0\u884C\u76D1\u63A7\u6392\u67E5\u65E5\u5FD7",
            icon: "ri:alert-line",
            color: v > 0 ? "#F56C6C" : "#67C23A",
            bg: v > 0 ? "#fef0f0" : "#f0f9eb",
            to: "/keeper/monitor"
          }
        ];
      }), P = A(() => {
        var _a, _b, _c, _d, _e2, _f, _g, _h;
        const l = n.value, i = (l == null ? void 0 : l.totalCount) || 0, p = (_) => i > 0 ? Math.round(_ / i * 100) : 0;
        return [
          {
            label: "\u8FD0\u884C\u4E2D",
            count: (_a = l == null ? void 0 : l.runningCount) != null ? _a : 0,
            percent: p((_b = l == null ? void 0 : l.runningCount) != null ? _b : 0),
            status: "success"
          },
          {
            label: "\u5DF2\u505C\u6B62",
            count: (_c = l == null ? void 0 : l.stoppedCount) != null ? _c : 0,
            percent: p((_d = l == null ? void 0 : l.stoppedCount) != null ? _d : 0),
            status: "warning"
          },
          {
            label: "\u672A\u5B89\u88C5",
            count: (_e2 = l == null ? void 0 : l.notInstalledCount) != null ? _e2 : 0,
            percent: p((_f = l == null ? void 0 : l.notInstalledCount) != null ? _f : 0),
            status: void 0
          },
          {
            label: "\u5F02\u5E38",
            count: (_g = l == null ? void 0 : l.errorCount) != null ? _g : 0,
            percent: p((_h = l == null ? void 0 : l.errorCount) != null ? _h : 0),
            status: "exception"
          }
        ];
      });
      function M() {
        return __async(this, null, function* () {
          w.value = true;
          try {
            const l = yield Q();
            n.value = l.data;
          } catch (e) {
          } finally {
            w.value = false;
          }
        });
      }
      function j() {
        return __async(this, null, function* () {
          k.value = true;
          try {
            const l = yield q();
            n.value = l.data;
          } catch (e) {
          } finally {
            k.value = false;
          }
        });
      }
      return L(() => {
        M();
      }), (l, i) => {
        const p = d("el-alert"), _ = d("el-card"), v = d("el-col"), $ = d("el-row"), m = d("el-button"), C = d("el-tag"), h = d("el-descriptions-item"), B = d("el-descriptions"), F = d("el-progress"), b = d("el-table-column"), V = d("el-table"), O = W("loading");
        return U((u(), f("div", J, [
          n.value ? (u(), x(p, {
            key: 0,
            class: "mb-4",
            type: n.value.nssm.isAvailable ? "success" : "warning",
            "show-icon": "",
            closable: false,
            title: n.value.nssm.isAvailable ? `ServiceKeeper \u5C31\u7EEA \xB7 NSSM ${n.value.nssm.version || "unknown"}\uFF08${n.value.nssm.source}\uFF09 \xB7 \u540E\u53F0\u76D1\u63A7\u5F15\u64CE${n.value.engine.isEngineRunning ? "\u8FD0\u884C\u4E2D" : "\u672A\u8FD0\u884C"}` : "\u672A\u68C0\u6D4B\u5230 NSSM \u53EF\u6267\u884C\u6587\u4EF6",
            description: n.value.nssm.isAvailable ? `NSSM \u8DEF\u5F84\uFF1A${n.value.nssm.resolvedPath} \uFF5C \u6700\u8FD1\u5FC3\u8DF3\uFF1A${n.value.engine.lastHeartbeatTime || "\u521D\u59CB\u5316\u4E2D"}\uFF08\u5468\u671F ${n.value.engine.intervalSeconds}s\uFF09` : n.value.nssm.message
          }, null, 8, [
            "type",
            "title",
            "description"
          ])) : z("", true),
          s($, {
            gutter: 16,
            class: "mb-4"
          }, {
            default: t(() => [
              (u(true), f(R, null, D(I.value, (e) => (u(), x(v, {
                key: e.title,
                xs: 24,
                sm: 12,
                lg: 6,
                class: "mb-3 lg:mb-0"
              }, {
                default: t(() => [
                  s(_, {
                    shadow: "hover",
                    class: "cursor-pointer transition-all",
                    onClick: (xe) => r(g).push(e.to)
                  }, {
                    default: t(() => [
                      o("div", G, [
                        o("div", null, [
                          o("div", X, a(e.title), 1),
                          o("div", Y, a(e.value), 1),
                          o("div", Z, a(e.sub), 1)
                        ]),
                        o("div", {
                          class: "w-14 h-14 rounded-lg flex items-center justify-center",
                          style: E({
                            backgroundColor: e.bg
                          })
                        }, [
                          (u(), x(H(r(y)(e.icon)), {
                            style: E({
                              color: e.color,
                              fontSize: "28px"
                            })
                          }, null, 8, [
                            "style"
                          ]))
                        ], 4)
                      ])
                    ]),
                    _: 2
                  }, 1032, [
                    "onClick"
                  ])
                ]),
                _: 2
              }, 1024))), 128))
            ]),
            _: 1
          }),
          s($, {
            gutter: 16,
            class: "mb-4"
          }, {
            default: t(() => [
              s(v, {
                xs: 24,
                lg: 15,
                class: "mb-4 lg:mb-0"
              }, {
                default: t(() => [
                  s(_, {
                    shadow: "never",
                    class: "h-full"
                  }, {
                    header: t(() => [
                      o("div", ee, [
                        te,
                        o("div", se, [
                          s(m, {
                            size: "small",
                            icon: r(y)("ri:pulse-line"),
                            loading: k.value,
                            onClick: j
                          }, {
                            default: t(() => [
                              c(" \u7ACB\u5373\u5DE1\u68C0 ")
                            ]),
                            _: 1
                          }, 8, [
                            "icon",
                            "loading"
                          ]),
                          s(m, {
                            size: "small",
                            icon: r(y)("ep:refresh"),
                            onClick: M
                          }, {
                            default: t(() => [
                              c(" \u5237\u65B0\u6982\u89C8 ")
                            ]),
                            _: 1
                          }, 8, [
                            "icon"
                          ])
                        ])
                      ])
                    ]),
                    default: t(() => [
                      n.value ? (u(), x(B, {
                        key: 0,
                        column: 2,
                        border: "",
                        size: "small",
                        class: "mb-4"
                      }, {
                        default: t(() => [
                          s(h, {
                            label: "NSSM \u72B6\u6001"
                          }, {
                            default: t(() => [
                              s(C, {
                                type: n.value.nssm.isAvailable ? "success" : "danger",
                                size: "small"
                              }, {
                                default: t(() => [
                                  c(a(n.value.nssm.isAvailable ? "\u53EF\u7528" : "\u672A\u5C31\u7EEA"), 1)
                                ]),
                                _: 1
                              }, 8, [
                                "type"
                              ]),
                              o("span", ne, a(n.value.nssm.version || "-") + "\uFF08" + a(n.value.nssm.source) + "\uFF09 ", 1)
                            ]),
                            _: 1
                          }),
                          s(h, {
                            label: "\u76D1\u63A7\u5F15\u64CE"
                          }, {
                            default: t(() => [
                              s(C, {
                                type: n.value.engine.isEngineRunning ? "success" : "danger",
                                size: "small"
                              }, {
                                default: t(() => [
                                  c(a(n.value.engine.isEngineRunning ? "\u8FD0\u884C\u4E2D" : "\u5DF2\u505C\u6B62"), 1)
                                ]),
                                _: 1
                              }, 8, [
                                "type"
                              ]),
                              o("span", le, " \u5468\u671F " + a(n.value.engine.intervalSeconds) + "s \xB7 \u5DF2\u5DE1\u68C0 " + a(n.value.engine.totalPollCycles) + " \u8F6E ", 1)
                            ]),
                            _: 1
                          }),
                          s(h, {
                            label: "\u6700\u8FD1\u5FC3\u8DF3\u65F6\u95F4"
                          }, {
                            default: t(() => [
                              c(a(n.value.engine.lastHeartbeatTime || "\u7B49\u5F85\u9996\u8F6E\u5FC3\u8DF3"), 1)
                            ]),
                            _: 1
                          }),
                          s(h, {
                            label: "NSSM \u8DEF\u5F84"
                          }, {
                            default: t(() => [
                              o("span", oe, a(n.value.nssm.resolvedPath || "\u672A\u627E\u5230"), 1)
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      })) : z("", true),
                      o("div", ae, [
                        (u(true), f(R, null, D(P.value, (e) => (u(), f("div", {
                          key: e.label
                        }, [
                          o("div", ie, [
                            o("span", re, a(e.label), 1),
                            o("span", ce, a(e.count) + " (" + a(e.percent) + "%) ", 1)
                          ]),
                          s(F, {
                            percentage: e.percent,
                            status: e.status,
                            "stroke-width": 8,
                            "show-text": false
                          }, null, 8, [
                            "percentage",
                            "status"
                          ])
                        ]))), 128))
                      ])
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              }),
              s(v, {
                xs: 24,
                lg: 9
              }, {
                default: t(() => [
                  s(_, {
                    shadow: "never",
                    class: "h-full"
                  }, {
                    header: t(() => [
                      ue
                    ]),
                    default: t(() => [
                      o("div", de, [
                        s(m, {
                          type: "primary",
                          icon: r(y)("ri:apps-2-line"),
                          onClick: i[0] || (i[0] = (e) => r(g).push("/keeper/services"))
                        }, {
                          default: t(() => [
                            c(" \u670D\u52A1\u7BA1\u7406 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ]),
                        s(m, {
                          type: "success",
                          plain: "",
                          icon: r(y)("ri:pulse-line"),
                          onClick: i[1] || (i[1] = (e) => r(g).push("/keeper/monitor"))
                        }, {
                          default: t(() => [
                            c(" \u8FD0\u884C\u76D1\u63A7 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ]),
                        s(m, {
                          plain: "",
                          icon: r(y)("ri:admin-line"),
                          onClick: i[2] || (i[2] = (e) => r(g).push("/system/user/index"))
                        }, {
                          default: t(() => [
                            c(" \u7528\u6237\u6743\u9650\u7BA1\u7406 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ]),
                        s(m, {
                          plain: "",
                          icon: r(y)("ri:history-fill"),
                          onClick: i[3] || (i[3] = (e) => r(g).push("/system/audit/index"))
                        }, {
                          default: t(() => [
                            c(" \u7CFB\u7EDF\u64CD\u4F5C\u65E5\u5FD7 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ])
                      ]),
                      pe
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              })
            ]),
            _: 1
          }),
          s(_, {
            shadow: "never"
          }, {
            header: t(() => [
              o("div", _e, [
                ve,
                o("div", me, [
                  s(m, {
                    link: "",
                    type: "primary",
                    onClick: i[4] || (i[4] = (e) => r(g).push("/keeper/monitor"))
                  }, {
                    default: t(() => [
                      c(" \u8FDB\u5165\u8FD0\u884C\u76D1\u63A7 ")
                    ]),
                    _: 1
                  }),
                  s(m, {
                    link: "",
                    type: "primary",
                    onClick: i[5] || (i[5] = (e) => r(g).push("/keeper/services"))
                  }, {
                    default: t(() => [
                      c(" \u7BA1\u7406\u5168\u90E8\u670D\u52A1 ")
                    ]),
                    _: 1
                  })
                ])
              ])
            ]),
            default: t(() => {
              var _a;
              return [
                s(V, {
                  data: (((_a = n.value) == null ? void 0 : _a.services) || []).slice(0, 10),
                  size: "small",
                  "empty-text": "\u6682\u65E0\u6258\u7BA1\u670D\u52A1\uFF0C\u70B9\u51FB\u201C\u670D\u52A1\u7BA1\u7406\u201D\u65B0\u589E\u7B2C\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1"
                }, {
                  default: t(() => [
                    s(b, {
                      prop: "serviceName",
                      label: "\u670D\u52A1\u540D",
                      "min-width": "140",
                      "show-overflow-tooltip": ""
                    }),
                    s(b, {
                      prop: "displayName",
                      label: "\u5C55\u793A\u540D",
                      "min-width": "150",
                      "show-overflow-tooltip": ""
                    }),
                    s(b, {
                      label: "\u72B6\u6001",
                      width: "100",
                      align: "center"
                    }, {
                      default: t(({ row: e }) => {
                        var _a2, _b;
                        return [
                          s(C, {
                            size: "small",
                            type: (_b = (_a2 = N[e.status]) == null ? void 0 : _a2.type) != null ? _b : "info"
                          }, {
                            default: t(() => {
                              var _a3, _b2;
                              return [
                                c(a((_b2 = (_a3 = N[e.status]) == null ? void 0 : _a3.label) != null ? _b2 : e.status), 1)
                              ];
                            }),
                            _: 2
                          }, 1032, [
                            "type"
                          ])
                        ];
                      }),
                      _: 1
                    }),
                    s(b, {
                      label: "PID",
                      width: "85",
                      align: "center"
                    }, {
                      default: t(({ row: e }) => [
                        e.pid ? (u(), f("span", fe, a(e.pid), 1)) : (u(), f("span", ge, "-"))
                      ]),
                      _: 1
                    }),
                    s(b, {
                      label: "\u5185\u5B58 (MB)",
                      width: "100",
                      align: "right"
                    }, {
                      default: t(({ row: e }) => [
                        e.workingSetMb != null ? (u(), f("span", be, a(Number(e.workingSetMb).toFixed(1)) + " MB ", 1)) : (u(), f("span", ye, "-"))
                      ]),
                      _: 1
                    }),
                    s(b, {
                      prop: "workDirectory",
                      label: "\u5DE5\u4F5C\u76EE\u5F55",
                      "min-width": "200",
                      "show-overflow-tooltip": ""
                    }),
                    s(b, {
                      label: "\u6700\u540E\u5DE1\u68C0\u65F6\u95F4",
                      width: "165"
                    }, {
                      default: t(({ row: e }) => [
                        c(a(e.lastCheckTime || "\u5C1A\u672A\u5DE1\u68C0"), 1)
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }, 8, [
                  "data"
                ])
              ];
            }),
            _: 1
          })
        ])), [
          [
            O,
            w.value
          ]
        ]);
      };
    }
  });
}));
export {
  __tla,
  Se as default
};
