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
import { aR as y, d as ne, q as re, v as M, y as de, J as ue, r as u, o as m, h as P, i as a, b as t, g as c, c as p, Q as h, R as U, f as b, e as me, U as R, V as C, __tla as __tla_0 } from "./index-CgKz9MIP.js";
let _, B, Ae, we, ke, Ue, Ve, Ce, Se;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let ie, pe, ce, be, fe, he, ge, ye, Te, ve;
  B = [
    {
      value: "ServiceStoppedUnexpectedly",
      label: "\u670D\u52A1\u5F02\u5E38\u505C\u6B62",
      tagType: "danger"
    },
    {
      value: "RestartFailed",
      label: "\u670D\u52A1\u91CD\u542F\u5931\u8D25",
      tagType: "danger"
    },
    {
      value: "UpgradeSucceeded",
      label: "\u5347\u7EA7\u6210\u529F",
      tagType: "success"
    },
    {
      value: "UpgradeFailed",
      label: "\u5347\u7EA7/\u56DE\u6EDA\u5931\u8D25",
      tagType: "danger"
    },
    {
      value: "RollbackTriggered",
      label: "\u89E6\u53D1\u56DE\u6EDA",
      tagType: "warning"
    },
    {
      value: "ServiceRecovered",
      label: "\u670D\u52A1\u6062\u590D\u8FD0\u884C",
      tagType: "success"
    }
  ];
  _ = {
    Smtp: {
      label: "SMTP \u90AE\u4EF6",
      tagType: "primary"
    },
    Feishu: {
      label: "\u98DE\u4E66\u673A\u5668\u4EBA",
      tagType: "info"
    },
    DingTalk: {
      label: "\u9489\u9489\u673A\u5668\u4EBA",
      tagType: "warning"
    },
    WeCom: {
      label: "\u4F01\u4E1A\u5FAE\u4FE1",
      tagType: "success"
    },
    CustomWebhook: {
      label: "\u81EA\u5B9A\u4E49 Webhook",
      tagType: "danger"
    }
  };
  Ve = () => y.request("get", "/notification/channels");
  ke = (i) => y.request("post", "/notification/channels", {
    data: i
  });
  Se = (i, w) => y.request("put", `/notification/channels/${i}`, {
    data: w
  });
  Ue = (i) => y.request("delete", `/notification/channels/${i}`);
  Ce = (i) => y.request("post", `/notification/channels/${i}/test`, {
    timeout: 3e4
  });
  we = (i) => y.request("get", "/notification/records", {
    params: i
  });
  ie = b("div", {
    class: "text-[11px] text-gray-400 leading-tight mt-1"
  }, " \u540C\u4E00\u670D\u52A1\u540C\u7C7B\u6545\u969C\u51B7\u5374\u671F\uFF080 \u8868\u793A\u4E0D\u51B7\u5374\uFF0C\u9ED8\u8BA4 15 \u5206\u949F\uFF09 ", -1);
  pe = {
    class: "w-full"
  };
  ce = {
    class: "mt-1"
  };
  be = {
    key: 0,
    class: "text-[11px] text-amber-600 leading-tight mt-1"
  };
  fe = {
    key: 0,
    class: "text-[11px] text-amber-600 leading-tight mt-1"
  };
  he = {
    class: "w-full flex flex-col gap-2"
  };
  ge = {
    key: 0,
    class: "ml-2 text-[11px] text-amber-600"
  };
  ye = {
    class: "w-full"
  };
  Te = {
    class: "mt-1.5 flex flex-wrap items-center gap-1"
  };
  ve = b("span", {
    class: "text-[11px] text-gray-500"
  }, "\u70B9\u51FB\u63D2\u5165\u5360\u4F4D\u7B26\uFF1A", -1);
  Ae = ne({
    __name: "ChannelForm",
    props: {
      visible: {
        type: Boolean
      },
      editingChannel: {},
      submitting: {
        type: Boolean
      }
    },
    emits: [
      "update:visible",
      "submit"
    ],
    setup(i, { emit: w }) {
      const V = i, A = w, T = re(), k = M(() => {
        var _a;
        return !!((_a = V.editingChannel) == null ? void 0 : _a.id);
      }), O = M(() => k.value ? "\u7F16\u8F91\u544A\u8B66\u901A\u77E5\u6E20\u9053" : "\u65B0\u589E\u544A\u8B66\u901A\u77E5\u6E20\u9053"), q = [
        {
          label: _.Smtp.label,
          value: "Smtp"
        },
        {
          label: _.Feishu.label,
          value: "Feishu"
        },
        {
          label: _.DingTalk.label,
          value: "DingTalk"
        },
        {
          label: _.WeCom.label,
          value: "WeCom"
        },
        {
          label: _.CustomWebhook.label,
          value: "CustomWebhook"
        }
      ], L = [
        "{{serviceName}}",
        "{{displayName}}",
        "{{eventType}}",
        "{{title}}",
        "{{reason}}",
        "{{occurredAt}}",
        "{{recentErrorLogs}}",
        "{{content}}"
      ], W = [
        "ServiceStoppedUnexpectedly",
        "RestartFailed",
        "UpgradeFailed",
        "RollbackTriggered",
        "ServiceRecovered"
      ], e = de({
        name: "",
        channelType: "Feishu",
        isEnabled: true,
        cooldownMinutes: 15,
        subscribedEvents: [
          ...W
        ],
        smtpHost: "",
        smtpPort: 465,
        smtpSecurityMode: "SslOnConnect",
        smtpUsername: "",
        smtpPassword: "",
        smtpFromAddress: "",
        smtpFromName: "ServiceKeeper",
        smtpToAddresses: "",
        imWebhookUrl: "",
        imSecret: "",
        imAtAll: false,
        customWebhookUrl: "",
        customHttpMethod: "POST",
        customContentType: "application/json",
        customBodyTemplate: "",
        customHeaders: []
      });
      function j(s) {
        for (let l = 0; l < s.length; l++) {
          const n = s.charCodeAt(l);
          if (n <= 31 || n === 127) return true;
        }
        return false;
      }
      function N(s, l, n) {
        const r = (l != null ? l : "").trim();
        if (!r) {
          n(new Error("\u8BF7\u8F93\u5165 Webhook URL"));
          return;
        }
        if (j(r)) {
          n(new Error("Webhook URL \u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26"));
          return;
        }
        try {
          const d = new URL(r);
          if (d.protocol !== "http:" && d.protocol !== "https:") {
            n(new Error("\u4EC5\u5141\u8BB8 http:// \u6216 https:// \u534F\u8BAE"));
            return;
          }
        } catch (e2) {
          n(new Error("\u8BF7\u8F93\u5165\u5408\u6CD5\u7684\u7EDD\u5BF9 URL \u5730\u5740"));
          return;
        }
        n();
      }
      const J = M(() => {
        const s = {
          name: [
            {
              required: true,
              message: "\u8BF7\u8F93\u5165\u6E20\u9053\u540D\u79F0",
              trigger: "blur"
            },
            {
              max: 128,
              message: "\u6E20\u9053\u540D\u79F0\u4E0D\u80FD\u8D85\u8FC7 128 \u4E2A\u5B57\u7B26",
              trigger: "blur"
            }
          ],
          channelType: [
            {
              required: true,
              message: "\u8BF7\u9009\u62E9\u901A\u77E5\u6E20\u9053\u7C7B\u578B",
              trigger: "change"
            }
          ],
          cooldownMinutes: [
            {
              required: true,
              message: "\u8BF7\u586B\u5199\u51B7\u5374\u5206\u949F\u6570",
              trigger: "change"
            }
          ]
        };
        return e.channelType === "Smtp" ? (s.smtpHost = [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165 SMTP \u670D\u52A1\u5668\u5730\u5740",
            trigger: "blur"
          }
        ], s.smtpPort = [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165 SMTP \u7AEF\u53E3",
            trigger: "change"
          }
        ], s.smtpFromAddress = [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u53D1\u4EF6\u4EBA\u90AE\u7BB1",
            trigger: "blur"
          }
        ], s.smtpToAddresses = [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u6536\u4EF6\u4EBA\u90AE\u7BB1\uFF08\u591A\u4E2A\u7528\u9017\u53F7\u6216\u5206\u53F7\u5206\u9694\uFF09",
            trigger: "blur"
          }
        ]) : e.channelType === "Feishu" || e.channelType === "DingTalk" || e.channelType === "WeCom" ? s.imWebhookUrl = [
          {
            required: true,
            validator: N,
            trigger: "blur"
          }
        ] : e.channelType === "CustomWebhook" && (s.customWebhookUrl = [
          {
            required: true,
            validator: N,
            trigger: "blur"
          }
        ], s.customContentType = [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165 Content-Type",
            trigger: "blur"
          }
        ]), s;
      });
      function D() {
        e.smtpHost = "", e.smtpPort = 465, e.smtpSecurityMode = "SslOnConnect", e.smtpUsername = "", e.smtpPassword = "", e.smtpFromAddress = "", e.smtpFromName = "ServiceKeeper", e.smtpToAddresses = "", e.imWebhookUrl = "", e.imSecret = "", e.imAtAll = false, e.customWebhookUrl = "", e.customHttpMethod = "POST", e.customContentType = "application/json", e.customBodyTemplate = "", e.customHeaders = [];
      }
      function $(s) {
        var _a, _b, _c, _d, _e, _f, _g, _h, _i, _j, _k, _l, _m;
        if (D(), !s) {
          e.name = "", e.channelType = "Feishu", e.isEnabled = true, e.cooldownMinutes = 15, e.subscribedEvents = [
            ...W
          ];
          return;
        }
        e.name = s.name, e.channelType = s.channelType, e.isEnabled = s.isEnabled, e.cooldownMinutes = s.cooldownMinutes, e.subscribedEvents = [
          ...s.subscribedEvents || []
        ];
        try {
          const l = JSON.parse(s.configJson || "{}");
          if (s.channelType === "Smtp") e.smtpHost = (_a = l.host) != null ? _a : "", e.smtpPort = Number(l.port) || 465, e.smtpSecurityMode = (_b = l.securityMode) != null ? _b : "SslOnConnect", e.smtpUsername = (_c = l.username) != null ? _c : "", e.smtpPassword = (_d = l.password) != null ? _d : "", e.smtpFromAddress = (_e = l.fromAddress) != null ? _e : "", e.smtpFromName = (_f = l.fromName) != null ? _f : "", e.smtpToAddresses = Array.isArray(l.toAddresses) ? l.toAddresses.join(", ") : (_g = l.toAddresses) != null ? _g : "";
          else if (s.channelType === "Feishu" || s.channelType === "DingTalk" || s.channelType === "WeCom") e.imWebhookUrl = (_h = l.webhookUrl) != null ? _h : "", e.imSecret = (_i = l.secret) != null ? _i : "", e.imAtAll = !!l.atAll;
          else if (s.channelType === "CustomWebhook") {
            e.customWebhookUrl = (_j = l.webhookUrl) != null ? _j : "", e.customHttpMethod = String((_k = l.httpMethod) != null ? _k : "POST").toUpperCase() === "PUT" ? "PUT" : "POST", e.customContentType = (_l = l.contentType) != null ? _l : "application/json", e.customBodyTemplate = (_m = l.bodyTemplate) != null ? _m : "";
            const n = l.headers;
            e.customHeaders = n ? Object.entries(n).map(([r, d]) => ({
              key: r,
              value: String(d != null ? d : "")
            })) : [];
          }
        } catch (e2) {
        }
      }
      ue(() => [
        V.visible,
        V.editingChannel
      ], ([s]) => {
        var _a;
        s && ($(V.editingChannel), (_a = T.value) == null ? void 0 : _a.clearValidate());
      }, {
        immediate: true
      });
      function z() {
        var _a;
        (_a = T.value) == null ? void 0 : _a.clearValidate();
      }
      function K() {
        e.customHeaders.push({
          key: "",
          value: ""
        });
      }
      function I(s) {
        e.customHeaders.splice(s, 1);
      }
      function Q(s) {
        e.customBodyTemplate = `${e.customBodyTemplate}${s}`;
      }
      function Y() {
        e.subscribedEvents = B.map((s) => s.value);
      }
      function G() {
        if (e.channelType === "Smtp") return JSON.stringify({
          host: e.smtpHost.trim(),
          port: e.smtpPort,
          securityMode: e.smtpSecurityMode,
          username: e.smtpUsername.trim(),
          password: e.smtpPassword,
          fromAddress: e.smtpFromAddress.trim(),
          fromName: e.smtpFromName.trim(),
          toAddresses: e.smtpToAddresses.trim()
        });
        if (e.channelType === "Feishu" || e.channelType === "DingTalk" || e.channelType === "WeCom") return JSON.stringify({
          webhookUrl: e.imWebhookUrl.trim(),
          secret: e.imSecret.trim(),
          atAll: e.imAtAll
        });
        const s = {};
        for (const l of e.customHeaders) {
          const n = l.key.trim();
          n && (s[n] = l.value);
        }
        return JSON.stringify({
          webhookUrl: e.customWebhookUrl.trim(),
          httpMethod: e.customHttpMethod,
          contentType: e.customContentType.trim() || "application/json",
          headers: Object.keys(s).length > 0 ? s : void 0,
          bodyTemplate: e.customBodyTemplate || void 0
        });
      }
      function X() {
        return __async(this, null, function* () {
          if (!T.value) return;
          try {
            yield T.value.validate();
          } catch (e2) {
            return;
          }
          const s = {
            name: e.name.trim(),
            channelType: e.channelType,
            isEnabled: e.isEnabled,
            cooldownMinutes: e.cooldownMinutes,
            subscribedEvents: [
              ...e.subscribedEvents
            ],
            configJson: G()
          };
          A("submit", s);
        });
      }
      function Z() {
        A("update:visible", false);
      }
      return (s, l) => {
        const n = u("el-input"), r = u("el-form-item"), d = u("el-col"), f = u("el-option"), x = u("el-select"), g = u("el-row"), F = u("el-switch"), H = u("el-input-number"), ee = u("el-checkbox"), te = u("el-checkbox-group"), v = u("el-button"), le = u("el-divider"), oe = u("el-tag"), ae = u("el-form"), se = u("el-dialog");
        return m(), P(se, {
          "model-value": s.visible,
          title: O.value,
          width: "720px",
          "destroy-on-close": "",
          "onUpdate:modelValue": l[20] || (l[20] = (o) => A("update:visible", o))
        }, {
          footer: a(() => [
            t(v, {
              onClick: Z
            }, {
              default: a(() => [
                c("\u53D6\u6D88")
              ]),
              _: 1
            }),
            t(v, {
              type: "primary",
              loading: s.submitting,
              onClick: X
            }, {
              default: a(() => [
                c(" \u4FDD\u5B58\u6E20\u9053 ")
              ]),
              _: 1
            }, 8, [
              "loading"
            ])
          ]),
          default: a(() => [
            t(ae, {
              ref_key: "formRef",
              ref: T,
              model: e,
              rules: J.value,
              "label-width": "120px",
              class: "pr-2"
            }, {
              default: a(() => [
                t(g, {
                  gutter: 16
                }, {
                  default: a(() => [
                    t(d, {
                      span: 12
                    }, {
                      default: a(() => [
                        t(r, {
                          label: "\u6E20\u9053\u540D\u79F0",
                          prop: "name"
                        }, {
                          default: a(() => [
                            t(n, {
                              modelValue: e.name,
                              "onUpdate:modelValue": l[0] || (l[0] = (o) => e.name = o),
                              placeholder: "\u5982\uFF1A\u8FD0\u7EF4\u503C\u73ED\u98DE\u4E66\u7FA4",
                              maxlength: "128",
                              clearable: ""
                            }, null, 8, [
                              "modelValue"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }),
                    t(d, {
                      span: 12
                    }, {
                      default: a(() => [
                        t(r, {
                          label: "\u6E20\u9053\u7C7B\u578B",
                          prop: "channelType"
                        }, {
                          default: a(() => [
                            t(x, {
                              modelValue: e.channelType,
                              "onUpdate:modelValue": l[1] || (l[1] = (o) => e.channelType = o),
                              class: "w-full",
                              onChange: z
                            }, {
                              default: a(() => [
                                (m(), p(h, null, U(q, (o) => t(f, {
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
                        })
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                t(g, {
                  gutter: 16
                }, {
                  default: a(() => [
                    t(d, {
                      span: 12
                    }, {
                      default: a(() => [
                        t(r, {
                          label: "\u542F\u7528\u72B6\u6001",
                          prop: "isEnabled"
                        }, {
                          default: a(() => [
                            t(F, {
                              modelValue: e.isEnabled,
                              "onUpdate:modelValue": l[2] || (l[2] = (o) => e.isEnabled = o),
                              "active-text": "\u542F\u7528",
                              "inactive-text": "\u505C\u7528"
                            }, null, 8, [
                              "modelValue"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }),
                    t(d, {
                      span: 12
                    }, {
                      default: a(() => [
                        t(r, {
                          label: "\u9632\u98CE\u66B4\u51B7\u5374(\u5206)",
                          prop: "cooldownMinutes"
                        }, {
                          default: a(() => [
                            t(H, {
                              modelValue: e.cooldownMinutes,
                              "onUpdate:modelValue": l[3] || (l[3] = (o) => e.cooldownMinutes = o),
                              min: 0,
                              max: 1440,
                              step: 5,
                              class: "w-full"
                            }, null, 8, [
                              "modelValue"
                            ]),
                            ie
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                t(r, {
                  label: "\u8BA2\u9605\u544A\u8B66\u4E8B\u4EF6",
                  prop: "subscribedEvents"
                }, {
                  default: a(() => [
                    b("div", pe, [
                      t(te, {
                        modelValue: e.subscribedEvents,
                        "onUpdate:modelValue": l[4] || (l[4] = (o) => e.subscribedEvents = o)
                      }, {
                        default: a(() => [
                          (m(true), p(h, null, U(me(B), (o) => (m(), P(ee, {
                            key: o.value,
                            value: o.value
                          }, {
                            default: a(() => [
                              c(R(o.label), 1)
                            ]),
                            _: 2
                          }, 1032, [
                            "value"
                          ]))), 128))
                        ]),
                        _: 1
                      }, 8, [
                        "modelValue"
                      ]),
                      b("div", ce, [
                        t(v, {
                          link: "",
                          type: "primary",
                          size: "small",
                          onClick: Y
                        }, {
                          default: a(() => [
                            c(" \u5168\u9009 6 \u7C7B\u4E8B\u4EF6 ")
                          ]),
                          _: 1
                        })
                      ])
                    ])
                  ]),
                  _: 1
                }),
                t(le, {
                  "content-position": "left"
                }, {
                  default: a(() => [
                    c("\u6E20\u9053\u8FDE\u63A5\u53C2\u6570")
                  ]),
                  _: 1
                }),
                e.channelType === "Smtp" ? (m(), p(h, {
                  key: 0
                }, [
                  t(g, {
                    gutter: 16
                  }, {
                    default: a(() => [
                      t(d, {
                        span: 14
                      }, {
                        default: a(() => [
                          t(r, {
                            label: "SMTP \u4E3B\u673A",
                            prop: "smtpHost"
                          }, {
                            default: a(() => [
                              t(n, {
                                modelValue: e.smtpHost,
                                "onUpdate:modelValue": l[5] || (l[5] = (o) => e.smtpHost = o),
                                placeholder: "\u5982\uFF1Asmtp.exmail.qq.com",
                                clearable: ""
                              }, null, 8, [
                                "modelValue"
                              ])
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      }),
                      t(d, {
                        span: 10
                      }, {
                        default: a(() => [
                          t(r, {
                            label: "\u7AEF\u53E3",
                            prop: "smtpPort",
                            "label-width": "68px"
                          }, {
                            default: a(() => [
                              t(H, {
                                modelValue: e.smtpPort,
                                "onUpdate:modelValue": l[6] || (l[6] = (o) => e.smtpPort = o),
                                min: 1,
                                max: 65535,
                                class: "w-full"
                              }, null, 8, [
                                "modelValue"
                              ])
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  t(g, {
                    gutter: 16
                  }, {
                    default: a(() => [
                      t(d, {
                        span: 12
                      }, {
                        default: a(() => [
                          t(r, {
                            label: "\u52A0\u5BC6\u65B9\u5F0F",
                            prop: "smtpSecurityMode"
                          }, {
                            default: a(() => [
                              t(x, {
                                modelValue: e.smtpSecurityMode,
                                "onUpdate:modelValue": l[7] || (l[7] = (o) => e.smtpSecurityMode = o),
                                class: "w-full"
                              }, {
                                default: a(() => [
                                  t(f, {
                                    label: "SSL/TLS \u76F4\u8FDE (SslOnConnect)",
                                    value: "SslOnConnect"
                                  }),
                                  t(f, {
                                    label: "STARTTLS \u5347\u7EA7 (StartTls)",
                                    value: "StartTls"
                                  }),
                                  t(f, {
                                    label: "\u81EA\u52A8\u534F\u5546 (Auto)",
                                    value: "Auto"
                                  }),
                                  t(f, {
                                    label: "\u4E0D\u52A0\u5BC6 (None)",
                                    value: "None"
                                  })
                                ]),
                                _: 1
                              }, 8, [
                                "modelValue"
                              ])
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      }),
                      t(d, {
                        span: 12
                      }, {
                        default: a(() => [
                          t(r, {
                            label: "\u53D1\u4EF6\u4EBA\u540D\u79F0",
                            prop: "smtpFromName"
                          }, {
                            default: a(() => [
                              t(n, {
                                modelValue: e.smtpFromName,
                                "onUpdate:modelValue": l[8] || (l[8] = (o) => e.smtpFromName = o),
                                placeholder: "\u5982\uFF1AServiceKeeper \u544A\u8B66",
                                clearable: ""
                              }, null, 8, [
                                "modelValue"
                              ])
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  t(g, {
                    gutter: 16
                  }, {
                    default: a(() => [
                      t(d, {
                        span: 12
                      }, {
                        default: a(() => [
                          t(r, {
                            label: "\u8BA4\u8BC1\u7528\u6237\u540D",
                            prop: "smtpUsername"
                          }, {
                            default: a(() => [
                              t(n, {
                                modelValue: e.smtpUsername,
                                "onUpdate:modelValue": l[9] || (l[9] = (o) => e.smtpUsername = o),
                                placeholder: "SMTP \u767B\u5F55\u8D26\u53F7\uFF08\u53EF\u9009\uFF09",
                                clearable: ""
                              }, null, 8, [
                                "modelValue"
                              ])
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      }),
                      t(d, {
                        span: 12
                      }, {
                        default: a(() => [
                          t(r, {
                            label: "\u5BC6\u7801 / \u6388\u6743\u7801",
                            prop: "smtpPassword"
                          }, {
                            default: a(() => [
                              t(n, {
                                modelValue: e.smtpPassword,
                                "onUpdate:modelValue": l[10] || (l[10] = (o) => e.smtpPassword = o),
                                type: "password",
                                "show-password": "",
                                placeholder: "\u7559\u7A7A\u6216\u4FDD\u6301 ****** \u4E0D\u4FEE\u6539\u539F\u5BC6\u94A5"
                              }, null, 8, [
                                "modelValue"
                              ]),
                              k.value ? (m(), p("div", be, " \u7559\u7A7A\u6216\u4FDD\u6301\u63A9\u7801\uFF08******\uFF09\u4E0D\u4FEE\u6539\u539F\u5BC6\u94A5 ")) : C("", true)
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  t(r, {
                    label: "\u53D1\u4EF6\u4EBA\u90AE\u7BB1",
                    prop: "smtpFromAddress"
                  }, {
                    default: a(() => [
                      t(n, {
                        modelValue: e.smtpFromAddress,
                        "onUpdate:modelValue": l[11] || (l[11] = (o) => e.smtpFromAddress = o),
                        placeholder: "alerts@example.com",
                        clearable: ""
                      }, null, 8, [
                        "modelValue"
                      ])
                    ]),
                    _: 1
                  }),
                  t(r, {
                    label: "\u6536\u4EF6\u4EBA\u90AE\u7BB1",
                    prop: "smtpToAddresses"
                  }, {
                    default: a(() => [
                      t(n, {
                        modelValue: e.smtpToAddresses,
                        "onUpdate:modelValue": l[12] || (l[12] = (o) => e.smtpToAddresses = o),
                        type: "textarea",
                        rows: 2,
                        placeholder: "\u591A\u4E2A\u6536\u4EF6\u4EBA\u8BF7\u7528\u9017\u53F7(,)\u6216\u5206\u53F7(;)\u5206\u9694\uFF0C\u4F8B\u5982\uFF1Aops@example.com, dev@example.com"
                      }, null, 8, [
                        "modelValue"
                      ])
                    ]),
                    _: 1
                  })
                ], 64)) : e.channelType === "Feishu" || e.channelType === "DingTalk" || e.channelType === "WeCom" ? (m(), p(h, {
                  key: 1
                }, [
                  t(r, {
                    label: "Webhook URL",
                    prop: "imWebhookUrl"
                  }, {
                    default: a(() => [
                      t(n, {
                        modelValue: e.imWebhookUrl,
                        "onUpdate:modelValue": l[13] || (l[13] = (o) => e.imWebhookUrl = o),
                        placeholder: "https://open.feishu.cn/open-apis/bot/v2/hook/...",
                        clearable: ""
                      }, null, 8, [
                        "modelValue"
                      ])
                    ]),
                    _: 1
                  }),
                  e.channelType !== "WeCom" ? (m(), P(r, {
                    key: 0,
                    label: "\u52A0\u7B7E\u5BC6\u94A5 Secret",
                    prop: "imSecret"
                  }, {
                    default: a(() => [
                      t(n, {
                        modelValue: e.imSecret,
                        "onUpdate:modelValue": l[14] || (l[14] = (o) => e.imSecret = o),
                        type: "password",
                        "show-password": "",
                        placeholder: "\u53EF\u9009\uFF1B\u5F00\u542F\u673A\u5668\u4EBA\u7B7E\u540D\u6821\u9A8C\u65F6\u586B\u5199\uFF08\u7559\u7A7A\u6216\u4FDD\u6301 ****** \u4E0D\u4FEE\u6539\u539F\u5BC6\u94A5\uFF09"
                      }, null, 8, [
                        "modelValue"
                      ]),
                      k.value ? (m(), p("div", fe, " \u7559\u7A7A\u6216\u4FDD\u6301\u63A9\u7801\uFF08******\uFF09\u4E0D\u4FEE\u6539\u539F\u5BC6\u94A5 ")) : C("", true)
                    ]),
                    _: 1
                  })) : C("", true),
                  t(r, {
                    label: "@\u6240\u6709\u4EBA",
                    prop: "imAtAll"
                  }, {
                    default: a(() => [
                      t(F, {
                        modelValue: e.imAtAll,
                        "onUpdate:modelValue": l[15] || (l[15] = (o) => e.imAtAll = o),
                        "active-text": "\u5F00\u542F @all",
                        "inactive-text": "\u5173\u95ED"
                      }, null, 8, [
                        "modelValue"
                      ])
                    ]),
                    _: 1
                  })
                ], 64)) : (m(), p(h, {
                  key: 2
                }, [
                  t(g, {
                    gutter: 16
                  }, {
                    default: a(() => [
                      t(d, {
                        span: 17
                      }, {
                        default: a(() => [
                          t(r, {
                            label: "Webhook URL",
                            prop: "customWebhookUrl"
                          }, {
                            default: a(() => [
                              t(n, {
                                modelValue: e.customWebhookUrl,
                                "onUpdate:modelValue": l[16] || (l[16] = (o) => e.customWebhookUrl = o),
                                placeholder: "https://hooks.example.com/alerts",
                                clearable: ""
                              }, null, 8, [
                                "modelValue"
                              ])
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      }),
                      t(d, {
                        span: 7
                      }, {
                        default: a(() => [
                          t(r, {
                            label: "\u65B9\u6CD5",
                            prop: "customHttpMethod",
                            "label-width": "56px"
                          }, {
                            default: a(() => [
                              t(x, {
                                modelValue: e.customHttpMethod,
                                "onUpdate:modelValue": l[17] || (l[17] = (o) => e.customHttpMethod = o),
                                class: "w-full"
                              }, {
                                default: a(() => [
                                  t(f, {
                                    label: "POST",
                                    value: "POST"
                                  }),
                                  t(f, {
                                    label: "PUT",
                                    value: "PUT"
                                  })
                                ]),
                                _: 1
                              }, 8, [
                                "modelValue"
                              ])
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  t(r, {
                    label: "Content-Type",
                    prop: "customContentType"
                  }, {
                    default: a(() => [
                      t(n, {
                        modelValue: e.customContentType,
                        "onUpdate:modelValue": l[18] || (l[18] = (o) => e.customContentType = o),
                        placeholder: "application/json",
                        clearable: ""
                      }, null, 8, [
                        "modelValue"
                      ])
                    ]),
                    _: 1
                  }),
                  t(r, {
                    label: "\u81EA\u5B9A\u4E49\u8BF7\u6C42\u5934"
                  }, {
                    default: a(() => [
                      b("div", he, [
                        (m(true), p(h, null, U(e.customHeaders, (o, E) => (m(), p("div", {
                          key: E,
                          class: "flex items-center gap-2"
                        }, [
                          t(n, {
                            modelValue: o.key,
                            "onUpdate:modelValue": (S) => o.key = S,
                            placeholder: "Header \u540D\u79F0\uFF08\u5982 Authorization\uFF09",
                            class: "w-[210px]"
                          }, null, 8, [
                            "modelValue",
                            "onUpdate:modelValue"
                          ]),
                          t(n, {
                            modelValue: o.value,
                            "onUpdate:modelValue": (S) => o.value = S,
                            placeholder: "Header \u503C\uFF08\u654F\u611F\u5934\u7559\u7A7A\u6216\u4FDD\u6301 ****** \u4E0D\u4FEE\u6539\u539F\u503C\uFF09",
                            class: "flex-1"
                          }, null, 8, [
                            "modelValue",
                            "onUpdate:modelValue"
                          ]),
                          t(v, {
                            type: "danger",
                            link: "",
                            onClick: (S) => I(E)
                          }, {
                            default: a(() => [
                              c(" \u5220\u9664 ")
                            ]),
                            _: 2
                          }, 1032, [
                            "onClick"
                          ])
                        ]))), 128)),
                        b("div", null, [
                          t(v, {
                            size: "small",
                            plain: "",
                            onClick: K
                          }, {
                            default: a(() => [
                              c(" + \u6DFB\u52A0\u8BF7\u6C42\u5934 ")
                            ]),
                            _: 1
                          }),
                          k.value ? (m(), p("span", ge, " \u542B Authorization/Token/Secret/Key/Password \u7684\u8BF7\u6C42\u5934\u7559\u7A7A\u6216\u4FDD\u6301 ****** \u4E0D\u4FEE\u6539\u539F\u5BC6\u94A5 ")) : C("", true)
                        ])
                      ])
                    ]),
                    _: 1
                  }),
                  t(r, {
                    label: "Body \u6A21\u677F"
                  }, {
                    default: a(() => [
                      b("div", ye, [
                        t(n, {
                          modelValue: e.customBodyTemplate,
                          "onUpdate:modelValue": l[19] || (l[19] = (o) => e.customBodyTemplate = o),
                          type: "textarea",
                          rows: 4,
                          placeholder: '\u7559\u7A7A\u5C06\u53D1\u9001\u6807\u51C6 JSON\uFF1B\u652F\u6301\u6A21\u677F\u5982 {"service":"{{serviceName}}","title":"{{title}}","logs":"{{recentErrorLogs}}"}'
                        }, null, 8, [
                          "modelValue"
                        ]),
                        b("div", Te, [
                          ve,
                          (m(), p(h, null, U(L, (o) => t(oe, {
                            key: o,
                            size: "small",
                            effect: "plain",
                            class: "cursor-pointer font-mono",
                            onClick: (E) => Q(o)
                          }, {
                            default: a(() => [
                              c(R(o), 1)
                            ]),
                            _: 2
                          }, 1032, [
                            "onClick"
                          ])), 64))
                        ])
                      ])
                    ]),
                    _: 1
                  })
                ], 64))
              ]),
              _: 1
            }, 8, [
              "model",
              "rules"
            ])
          ]),
          _: 1
        }, 8, [
          "model-value",
          "title"
        ]);
      };
    }
  });
}));
export {
  _ as C,
  B as S,
  Ae as _,
  __tla,
  we as a,
  ke as c,
  Ue as d,
  Ve as g,
  Ce as t,
  Se as u
};
